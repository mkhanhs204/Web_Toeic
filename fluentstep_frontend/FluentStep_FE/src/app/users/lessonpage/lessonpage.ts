import { Component, AfterViewInit, OnInit, OnDestroy, ViewChild, ElementRef, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { SectionService } from '../../core/services/section.service';
import { MediaService } from '../../core/services/media.service';
import { CourseService } from '../../core/services/course.service';
import { LessonService } from '../../core/services/lesson.service';
import { UserProgressService } from '../../core/services/user-progress.service';
import { Section } from '../../core/models/section.model';
import { Course } from '../../core/models/course.model';
import { Level } from '../../core/models/level.model';
import { Lesson, LessonVocabulary } from '../../core/models/lesson.model';
import { UserProgress } from '../../core/models/user-progress.model';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-lessonpage',
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './lessonpage.html',
  styleUrl: './lessonpage.css',
})
export class Lessonpage implements AfterViewInit, OnInit, OnDestroy {
  @ViewChild('videoIframe', { static: false }) videoIframe?: ElementRef<HTMLIFrameElement>;
  
  currentSection: Section | null = null;
  currentCourse: Course | null = null;
  levels: Level[] = [];
  filteredLevels: Level[] = []; // Chỉ chứa level được chọn
  lessons: Lesson[] = [];
  sections: Section[] = [];
  allSectionsCache: Map<number, Section[]> = new Map(); // Cache sections theo lessonId
  currentLessonId: number = 0;
  videoEmbedUrl: SafeResourceUrl | null = null;
  documentEmbedUrl: SafeResourceUrl | null = null;
  loading: boolean = false;
  videoTransitioning: boolean = false; // Trạng thái đang chuyển đổi video
  selectedLevelId: number | null = null; // Level được chọn từ query params
  selectedLessonId: number | null = null; // Lesson được chọn từ query params
  lessonSearchQuery: string = '';
  lessonNoteText: string = '';
  noteSavedStatus: 'idle' | 'saved' = 'idle';
  
  // Progress tracking
  sectionProgressMap: Map<number, UserProgress> = new Map(); // Map sectionId -> progress
  youtubePlayer: any = null; // Public for template access
  private progressUpdateInterval: any = null;
  private currentUserId: number = 0;
  private currentVideoId: string | null = null;
  isYouTubeVideo: boolean = false; // Public for template access
  isGoogleDriveVideo: boolean = false; // Public for template access
  isCloudinaryVideo: boolean = false; // Public for template access
  cloudinaryVideoUrl: string | null = null; // Public for template access
  private videoStartTime: number = 0; // Timestamp when video started playing
  private videoWatchTime: number = 0; // Accumulated watch time in seconds
  private videoWatchInterval: any = null; // Interval to track watch time
  private isVideoPlaying: boolean = false; // Track if video is actually playing
  private lastPlayTime: number = 0; // Last time video was playing
  
  // Course progress for UI
  courseProgressPercent: number = 0; // Public for template access
  private totalSections: number = 0;
  private completedSections: number = 0;

  // TOEIC Vocabularies / Flashcards & Lesson metadata
  vocabularies: LessonVocabulary[] = [];
  vocabLoading: boolean = false;
  currentVocabIndex: number = 0;
  isVocabFlipped: boolean = false;
  masteredVocabIds: Set<number> = new Set<number>();
  private lessonMetaMap: Map<number, Lesson> = new Map<number, Lesson>();

  constructor(
    private sectionService: SectionService,
    private mediaService: MediaService,
    private courseService: CourseService,
    private lessonService: LessonService,
    private userProgressService: UserProgressService,
    private sanitizer: DomSanitizer,
    private route: ActivatedRoute,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {
    const user = this.authService.getCurrentUser();
    if (user) {
      this.currentUserId = user.id;
      console.log('Current User ID:', this.currentUserId);
    } else {
      console.warn('No user found in auth service');
    }
  }

  ngOnInit(): void {
    if (!this.authService.isLoggedIn()) {
      // Điều hướng về trang login
      this.router.navigate(['/login'], {
        queryParams: { redirect: this.router.url }
      });
      return;
    }

    // Đọc levelId và lessonId từ query params
    this.route.queryParams.subscribe(params => {
      const levelId = params['levelId'] ? +params['levelId'] : null;
      const lessonId = params['lessonId'] ? +params['lessonId'] : null;
      this.selectedLevelId = levelId;
      this.selectedLessonId = lessonId;
      this.loadCourseData();
    });
  }

  ngAfterViewInit(): void {
    this.loadYouTubeAPI();
  }

  ngOnDestroy(): void {
    this.cleanupVideoTracking();
  }

  private loadYouTubeAPI(): void {
    if ((window as any).YT && (window as any).YT.Player) {
      return; // Already loaded
    }

    // Check if script is already being loaded
    if (document.querySelector('script[src="https://www.youtube.com/iframe_api"]')) {
      return;
    }

    const tag = document.createElement('script');
    tag.src = 'https://www.youtube.com/iframe_api';
    const firstScriptTag = document.getElementsByTagName('script')[0];
    firstScriptTag.parentNode?.insertBefore(tag, firstScriptTag);

    // Store the callback
    const originalCallback = (window as any).onYouTubeIframeAPIReady;
    (window as any).onYouTubeIframeAPIReady = () => {
      if (originalCallback) {
        originalCallback();
      }
      // Try to initialize player if we have a current section
      if (this.currentSection && this.isYouTubeVideo && this.currentSection.id) {
        setTimeout(() => this.initYouTubePlayer(this.currentSection!), 100);
      }
    };
  }

  private cleanupVideoTracking(): void {
    // Cleanup YouTube tracking
    if (this.progressUpdateInterval) {
      clearInterval(this.progressUpdateInterval);
      this.progressUpdateInterval = null;
    }
    if (this.youtubePlayer) {
      try {
        this.youtubePlayer.destroy();
      } catch (e) {
        // Ignore errors
      }
      this.youtubePlayer = null;
    }
    
    // Cleanup Google Drive/Cloudinary tracking
    if (this.videoWatchInterval) {
      clearInterval(this.videoWatchInterval);
      this.videoWatchInterval = null;
    }
    
    // Cleanup Cloudinary video element
    const videoElement = document.getElementById('cloudinary-video') as HTMLVideoElement;
    if (videoElement) {
      videoElement.pause();
      videoElement.currentTime = 0;
    }
    
    this.videoStartTime = 0;
    this.videoWatchTime = 0;
    this.isVideoPlaying = false;
    this.lastPlayTime = 0;
  }

  showTranscriptBox: boolean = false;
  showTranscript(): void {
  this.showTranscriptBox = !this.showTranscriptBox;
}
activeTab: string = 'transcript';

setActiveTab(tab: string) {
  this.activeTab = tab;
}

  getCurrentUser() {
    return this.authService.getCurrentUser();
  }

  private getNoteStorageKey(lessonId: number): string {
    return `fluentstep_note_lesson_${lessonId}`;
  }

  private loadLessonNote(lessonId: number): void {
    this.noteSavedStatus = 'idle';
    if (!lessonId || typeof localStorage === 'undefined') {
      this.lessonNoteText = '';
      return;
    }
    this.lessonNoteText = localStorage.getItem(this.getNoteStorageKey(lessonId)) ?? '';
  }

  onLessonNoteChange(value: string): void {
    this.lessonNoteText = value;
    if (!this.currentLessonId || typeof localStorage === 'undefined') return;
    localStorage.setItem(this.getNoteStorageKey(this.currentLessonId), value);
    this.noteSavedStatus = 'saved';
  }

  getFilteredLessons(level: Level): Lesson[] {
    const items = [...(level.lessons || [])].sort(
      (a, b) => (this.getLessonMeta(a).dayNumber ?? a.sort_Order ?? 0) - (this.getLessonMeta(b).dayNumber ?? b.sort_Order ?? 0)
    );
    const query = this.lessonSearchQuery.trim().toLowerCase();
    if (!query) return items;

    return items.filter((lesson) => {
      const meta = this.getLessonMeta(lesson);
      const dayLabel = meta.dayNumber ? `day ${meta.dayNumber}` : '';
      const skillLabel = (meta.skill || '').toLowerCase();
      const titleMatch = (lesson.title || '').toLowerCase().includes(query);
      const metaMatch = dayLabel.includes(query) || skillLabel.includes(query);
      const cachedSections = lesson.id ? this.allSectionsCache.get(lesson.id) : undefined;
      const sectionMatch = (cachedSections ?? lesson.sections ?? []).some((s: any) =>
        (s.title || '').toLowerCase().includes(query)
      );
      return titleMatch || metaMatch || sectionMatch;
    });
  }

  getSkillBadgeClass(skill?: string): string {
    const normalized = (skill || '').toLowerCase();
    if (normalized.includes('listen')) return 'bg-sky-50 text-sky-700 border-sky-200';
    if (normalized.includes('read')) return 'bg-emerald-50 text-emerald-700 border-emerald-200';
    if (normalized.includes('vocab')) return 'bg-indigo-50 text-indigo-700 border-indigo-200';
    if (normalized.includes('grammar')) return 'bg-amber-50 text-amber-700 border-amber-200';
    return 'bg-slate-100 text-slate-600 border-slate-200';
  }

  getVocabMasteryPercent(): number {
    if (this.vocabularies.length === 0) return 0;
    return Math.round((this.masteredVocabIds.size / this.vocabularies.length) * 100);
  }

  private selectInitialLesson(): void {
    const initialLesson =
      (this.selectedLessonId
        ? this.lessons.find((l) => l.id === this.selectedLessonId)
        : null) ?? this.lessons[0];

    if (initialLesson && initialLesson.id !== undefined) {
      this.currentLessonId = initialLesson.id;
      this.loadSections(this.currentLessonId);
    }
  }

  get currentVocab(): LessonVocabulary | null {
    if (this.vocabularies.length === 0) return null;
    return this.vocabularies[this.currentVocabIndex] ?? this.vocabularies[0];
  }

  flipVocabCard(): void {
    this.isVocabFlipped = !this.isVocabFlipped;
  }

  selectVocabCard(index: number): void {
    if (index < 0 || index >= this.vocabularies.length) return;
    this.currentVocabIndex = index;
    this.isVocabFlipped = false;
  }

  prevVocabCard(): void {
    if (this.vocabularies.length === 0) return;
    this.currentVocabIndex = (this.currentVocabIndex - 1 + this.vocabularies.length) % this.vocabularies.length;
    this.isVocabFlipped = false;
  }

  nextVocabCard(): void {
    if (this.vocabularies.length === 0) return;
    this.currentVocabIndex = (this.currentVocabIndex + 1) % this.vocabularies.length;
    this.isVocabFlipped = false;
  }

  markVocabRemembered(remembered: boolean): void {
    const vocab = this.currentVocab;
    if (!vocab) return;
    if (remembered) {
      this.masteredVocabIds.add(vocab.id);
    } else {
      this.masteredVocabIds.delete(vocab.id);
    }
    this.nextVocabCard();
  }

  speakCurrentVocab(): void {
    const vocab = this.currentVocab;
    if (!vocab) return;

    if (vocab.audioUrl) {
      const audio = new Audio(vocab.audioUrl);
      audio.play().catch(() => this.speakWithSynthesis(vocab.word));
      return;
    }

    this.speakWithSynthesis(vocab.word);
  }

  private speakWithSynthesis(word: string): void {
    if (typeof window !== 'undefined' && 'speechSynthesis' in window) {
      const utterance = new SpeechSynthesisUtterance(word);
      utterance.lang = 'en-US';
      window.speechSynthesis.cancel();
      window.speechSynthesis.speak(utterance);
    }
  }

  getLessonMeta(lesson: Lesson): Lesson {
    if (lesson.id !== undefined) {
      return this.lessonMetaMap.get(lesson.id) ?? lesson;
    }
    return lesson;
  }

  private loadLessonMetadataForLevels(): void {
    for (const level of this.filteredLevels) {
      if (!level.id) continue;
      this.lessonService.getByLevel(level.id).subscribe({
        next: (items) => {
          for (const item of items) {
            if (item.id !== undefined) {
              this.lessonMetaMap.set(item.id, item);
            }
          }
          this.cdr.detectChanges();
        },
        error: () => {}
      });
    }
  }

  private loadVocabularies(lessonId: number): void {
    this.vocabLoading = true;
    this.vocabularies = [];
    this.currentVocabIndex = 0;
    this.isVocabFlipped = false;

    this.lessonService.getVocabularies(lessonId).subscribe({
      next: (items) => {
        this.vocabularies = [...items].sort((a, b) => a.sortOrder - b.sortOrder);
        this.vocabLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.vocabularies = [];
        this.vocabLoading = false;
      }
    });
  }

  // ================================================================
  //        VIDEO HANDLER (YouTube + Google Drive)
  // ================================================================

  private convertDriveUrl(url: string): string {
    if (!url) return '';

    const regex = /\/d\/(.*?)\//;
    const match = url.match(regex);

    if (match && match[1]) {
      const id = match[1];
      return `https://drive.google.com/file/d/${id}/preview`;
    }

    return url;
  }

  private buildEmbedUrl(url: string): string {
    if (!url) return '';

    if (url.includes('drive.google.com')) {
      return this.convertDriveUrl(url);
    }

    if (url.includes('cloudinary.com')) {
      return this.convertCloudinaryUrl(url);
    }

    // For YouTube, we'll use the embed URL but handle it differently
    return this.sectionService.getYouTubeEmbedUrl(url);
  }

  private convertCloudinaryUrl(url: string): string {
    if (!url) return '';

    // Cloudinary video URL format: https://res.cloudinary.com/{cloud_name}/video/upload/{version}/{public_id}.{format}
    // Convert to streaming URL for better playback
    if (url.includes('cloudinary.com') && url.includes('/video/upload/')) {
      // Extract the path after /video/upload/
      const uploadIndex = url.indexOf('/video/upload/');
      if (uploadIndex !== -1) {
        const uploadPathLength = '/video/upload/'.length;
        const pathAfterUpload = url.substring(uploadIndex + uploadPathLength);
        
        // Cloudinary supports streaming with f_auto for format optimization
        // Use streaming URL for better performance
        const baseUrl = url.substring(0, uploadIndex + uploadPathLength);
        
        // Add streaming transformation if not already present
        if (!pathAfterUpload.includes('f_auto')) {
          return `${baseUrl}f_auto,q_auto/${pathAfterUpload}`;
        }
        
        return url;
      }
    }

    return url;
  }

  private getYouTubeEmbedUrlWithTime(url: string, startSeconds: number): string {
    const baseUrl = this.sectionService.getYouTubeEmbedUrl(url);
    if (baseUrl.includes('youtube.com/embed/')) {
      return `${baseUrl}?start=${Math.floor(startSeconds)}&enablejsapi=1&origin=${window.location.origin}`;
    }
    return baseUrl;
  }

  selectSection(section: Section): void {
    // Kiểm tra nếu đang chuyển đến cùng section thì không làm gì
    if (this.currentSection?.id === section.id) {
      return;
    }

    // Lưu progress của section hiện tại trước khi chuyển
    if (this.currentSection?.id) {
      this.saveCurrentProgress();
    }

    // Cleanup video tracking
    this.cleanupVideoTracking();

    // Thêm fade out animation
    this.videoTransitioning = true;
    
    // Sau khi fade out, cập nhật section và fade in
    setTimeout(() => {
      this.currentSection = section;
      const docUrl = this.mediaService.toEmbedUrl(section.document_Url);
      this.documentEmbedUrl = docUrl ? this.sanitizer.bypassSecurityTrustResourceUrl(docUrl) : null;

      // Load progress cho section mới
      if (section.id) {
        this.loadSectionProgress(section.id);
      }

      // xử lý video
      if (!section.video_Url) {
        this.videoEmbedUrl = null;
        this.isYouTubeVideo = false;
        this.isGoogleDriveVideo = false;
        this.isCloudinaryVideo = false;
        this.cloudinaryVideoUrl = null;
      } else {
        // Kiểm tra loại video
        this.isYouTubeVideo = section.video_Url.includes('youtube.com') || section.video_Url.includes('youtu.be');
        this.isGoogleDriveVideo = section.video_Url.includes('drive.google.com');
        this.isCloudinaryVideo = section.video_Url.includes('cloudinary.com');
        
        if (this.isCloudinaryVideo && section.id) {
          // Cloudinary video - use HTML5 video element
          this.cloudinaryVideoUrl = this.convertCloudinaryUrl(section.video_Url);
          this.videoEmbedUrl = null; // Not using iframe for Cloudinary
          
          // Load progress để lấy thời gian đã xem trước đó
          const sectionId = section.id;
          setTimeout(() => {
            if (!sectionId) return;
            const progress = this.sectionProgressMap.get(sectionId);
            if (progress?.playbackPosition) {
              this.videoWatchTime = this.timeSpanToSeconds(progress.playbackPosition);
              console.log('Restored Cloudinary watch time:', this.videoWatchTime, 'seconds');
            } else {
              this.videoWatchTime = 0;
            }
            // Reset playing state
            this.isVideoPlaying = false;
            this.videoStartTime = 0;
            this.lastPlayTime = 0;
            this.startCloudinaryTracking(section);
          }, 1000);
        } else if (this.isYouTubeVideo && section.id) {
          // YouTube video - sử dụng YouTube API
          const sectionId = section.id; // Store to avoid undefined issues
          const progress = this.sectionProgressMap.get(sectionId);
          const startSeconds = progress?.playbackPosition 
            ? this.timeSpanToSeconds(progress.playbackPosition) 
            : 0;
          
          const embedUrl = this.getYouTubeEmbedUrlWithTime(section.video_Url, startSeconds);
          this.videoEmbedUrl = this.sanitizer.bypassSecurityTrustResourceUrl(embedUrl);
          
          setTimeout(() => this.initYouTubePlayer(section), 500);
        } else if (this.isGoogleDriveVideo && section.id) {
          // Google Drive video - track thời gian xem
          const embedUrl = this.buildEmbedUrl(section.video_Url);
          this.videoEmbedUrl = this.sanitizer.bypassSecurityTrustResourceUrl(embedUrl);
          
          // Load progress để lấy thời gian đã xem trước đó (async)
          // Bắt đầu track ngay, progress sẽ được load sau
          const sectionId = section.id; // Store to avoid undefined issues
          setTimeout(() => {
            if (!sectionId) return;
            const progress = this.sectionProgressMap.get(sectionId);
            if (progress?.playbackPosition) {
              this.videoWatchTime = this.timeSpanToSeconds(progress.playbackPosition);
              console.log('Restored Google Drive watch time:', this.videoWatchTime, 'seconds');
            } else {
              this.videoWatchTime = 0;
            }
            // Reset playing state - user needs to actually play video
            this.isVideoPlaying = false;
            this.videoStartTime = 0;
            this.lastPlayTime = 0;
            this.startGoogleDriveTracking(section);
          }, 1000);
        } else {
          // Other video types
          const embedUrl = this.buildEmbedUrl(section.video_Url);
          this.videoEmbedUrl = this.sanitizer.bypassSecurityTrustResourceUrl(embedUrl);
        }
      }

      // reset transcript khi đổi section
      this.showTranscriptBox = false;
      
      // Fade in sau khi đã cập nhật
      setTimeout(() => {
        this.videoTransitioning = false;
      }, 10);
    }, 150);
  }

  private initYouTubePlayer(section: Section): void {
    console.log('Initializing YouTube player for section:', section.id, section.video_Url);
    
    if (!(window as any).YT || !(window as any).YT.Player) {
      console.log('YouTube API not loaded yet, retrying...');
      // Retry after a delay (max 5 attempts)
      const retryCount = (this as any).__youtubeRetryCount || 0;
      if (retryCount < 5) {
        (this as any).__youtubeRetryCount = retryCount + 1;
        console.log(`Retry attempt ${retryCount + 1}/5`);
        setTimeout(() => this.initYouTubePlayer(section), 500);
      } else {
        // Fallback to iframe after max retries
        console.warn('YouTube API not available after 5 retries, using iframe fallback');
        (this as any).__youtubeRetryCount = 0;
      }
      return;
    }

    console.log('YouTube API is ready');
    // Reset retry count on success
    (this as any).__youtubeRetryCount = 0;

    const videoId = this.extractYouTubeVideoId(section.video_Url);
    if (!videoId || !section.id) {
      console.error('Cannot extract video ID or section ID is missing');
      return;
    }
    
    console.log('Extracted video ID:', videoId);

    // Destroy existing player if any
    if (this.youtubePlayer) {
      try {
        this.youtubePlayer.destroy();
      } catch (e) {
        // Ignore
      }
    }

    this.currentVideoId = videoId;
    const sectionId = section.id;
    if (!sectionId) return;
    
    const progress = this.sectionProgressMap.get(sectionId);
    const startSeconds = progress?.playbackPosition 
      ? this.timeSpanToSeconds(progress.playbackPosition) 
      : 0;

    // Wait for container to be available
    setTimeout(() => {
      const playerContainer = document.getElementById('youtube-player');
      if (!playerContainer) {
        console.warn('YouTube player container not found');
        return;
      }

      try {
        console.log('Creating YouTube player instance...');
        this.youtubePlayer = new (window as any).YT.Player('youtube-player', {
          videoId: videoId,
          width: '100%',
          height: '100%',
          playerVars: {
            autoplay: 0,
            start: Math.floor(startSeconds),
            enablejsapi: 1,
            origin: window.location.origin,
            rel: 0,
            modestbranding: 1
          },
          events: {
            onReady: (event: any) => {
              console.log('YouTube player ready');
              if (startSeconds > 0) {
                console.log('Seeking to saved position:', startSeconds);
                event.target.seekTo(startSeconds, true);
              }
              this.startProgressTracking(section.id!);
            },
            onStateChange: (event: any) => {
              const states = (window as any).YT.PlayerState;
              console.log('YouTube player state changed:', event.data);
              if (event.data === states.ENDED) {
                console.log('Video ended, marking section as completed');
                this.markSectionCompleted(section.id!);
              }
            },
            onError: (event: any) => {
              console.error('YouTube player error:', event.data);
            }
          }
        });
        console.log('YouTube player created successfully');
      } catch (e) {
        console.error('Error initializing YouTube player:', e);
      }
    }, 100);
  }

  private extractYouTubeVideoId(url: string): string | null {
    const regExp = /^.*(youtu.be\/|v\/|u\/\w\/|embed\/|watch\?v=|&v=)([^#&?]*).*/;
    const match = url.match(regExp);
    return (match && match[2].length === 11) ? match[2] : null;
  }

  private timeSpanToSeconds(timeSpan: string): number {
    // Convert "hh:mm:ss" or "mm:ss" to seconds
    const parts = timeSpan.split(':').map(Number);
    if (parts.length === 3) {
      return parts[0] * 3600 + parts[1] * 60 + parts[2];
    } else if (parts.length === 2) {
      return parts[0] * 60 + parts[1];
    }
    return 0;
  }

  private secondsToTimeSpan(seconds: number): string {
    const h = Math.floor(seconds / 3600);
    const m = Math.floor((seconds % 3600) / 60);
    const s = Math.floor(seconds % 60);
    if (h > 0) {
      return `${h.toString().padStart(2, '0')}:${m.toString().padStart(2, '0')}:${s.toString().padStart(2, '0')}`;
    }
    return `${m.toString().padStart(2, '0')}:${s.toString().padStart(2, '0')}`;
  }

  private startProgressTracking(sectionId: number): void {
    console.log('Starting progress tracking for section:', sectionId);
    
    if (this.progressUpdateInterval) {
      clearInterval(this.progressUpdateInterval);
    }

    this.progressUpdateInterval = setInterval(() => {
      if (!this.youtubePlayer || !this.currentSection?.id || this.currentSection.id !== sectionId) {
        console.log('Skipping progress update - player or section mismatch');
        return;
      }

      try {
        // Check if video is actually playing
        const playerState = this.youtubePlayer.getPlayerState();
        const isPlaying = playerState === (window as any).YT.PlayerState.PLAYING;
        
        if (!isPlaying) {
          // Don't update progress if video is not playing
          return;
        }

        const currentTime = this.youtubePlayer.getCurrentTime();
        const duration = this.youtubePlayer.getDuration();
        
        // Only update if currentTime > 0 (video actually started)
        if (currentTime <= 0 || duration <= 0) {
          return;
        }
        
        console.log(`Progress update - Section: ${sectionId}, Time: ${currentTime}/${duration}, Percent: ${((currentTime / duration) * 100).toFixed(2)}%`);
        
        const progressPercent = (currentTime / duration) * 100;
        this.updateProgress(sectionId, progressPercent, currentTime);
      } catch (e) {
        console.error('Error tracking progress:', e);
      }
    }, 5000); // Update every 5 seconds
  }

  private saveCurrentProgress(): void {
    if (!this.currentSection?.id) {
      return;
    }

    if (this.isYouTubeVideo && this.youtubePlayer) {
      // Save YouTube progress
      try {
        const currentTime = this.youtubePlayer.getCurrentTime();
        const duration = this.youtubePlayer.getDuration();
        
        if (duration > 0) {
          const progressPercent = (currentTime / duration) * 100;
          this.updateProgress(this.currentSection.id, progressPercent, currentTime);
        }
      } catch (e) {
        console.error('Error saving YouTube progress:', e);
      }
    } else if (this.isGoogleDriveVideo) {
      // Save Google Drive progress
      this.saveGoogleDriveProgress();
    } else if (this.isCloudinaryVideo) {
      // Save Cloudinary progress
      this.saveCloudinaryProgress();
    }
  }

  private startCloudinaryTracking(section: Section): void {
    const sectionId = section.id;
    if (!sectionId || !section.duration) {
      console.warn('Cannot track Cloudinary video - missing section ID or duration');
      return;
    }

    console.log('Starting Cloudinary video tracking for section:', section.id);
    
    // Cleanup existing interval
    if (this.videoWatchInterval) {
      clearInterval(this.videoWatchInterval);
    }

    // Reset tracking state
    this.isVideoPlaying = false;
    this.videoStartTime = 0;
    this.lastPlayTime = 0;

    // Track progress every 5 seconds using actual video currentTime
    this.videoWatchInterval = setInterval(() => {
      if (!this.currentSection?.id || this.currentSection.id !== sectionId) {
        return;
      }

      const videoElement = document.getElementById('cloudinary-video') as HTMLVideoElement;
      if (!videoElement) {
        return;
      }

      // Only track if video is actually playing
      if (videoElement.paused || videoElement.ended) {
        return;
      }

      const currentTime = videoElement.currentTime || 0;
      const duration = videoElement.duration || section.duration || 0;
      
      // Only update if currentTime > 0 (video actually started)
      if (currentTime <= 0 || duration <= 0) {
        return;
      }
      
      // Use actual video currentTime for progress
      const progressPercent = (currentTime / duration) * 100;
      const cappedProgress = Math.min(progressPercent, 100);
      const cappedWatchTime = Math.min(currentTime, duration);
      
      // Update watch time to match video currentTime
      this.videoWatchTime = cappedWatchTime;
      
      console.log(`Cloudinary progress - Section: ${sectionId}, Time: ${cappedWatchTime.toFixed(2)}/${duration.toFixed(2)}s, Percent: ${cappedProgress.toFixed(2)}%`);
      
      // Update progress every 5 seconds
      this.updateProgress(sectionId, cappedProgress, cappedWatchTime);
      
      // Auto-complete if >= 80%
      if (cappedProgress >= 80) {
        const progress = this.sectionProgressMap.get(sectionId);
        if (progress && !progress.isCompleted) {
          console.log('Auto-marking Cloudinary section as completed (>=80%)');
          this.markSectionCompleted(sectionId);
        }
      }
    }, 5000); // Update every 5 seconds
  }

  private saveCloudinaryProgress(): void {
    if (!this.currentSection?.id || !this.isCloudinaryVideo) {
      return;
    }

    try {
      const videoElement = document.getElementById('cloudinary-video') as HTMLVideoElement;
      if (!videoElement) {
        return;
      }

      const currentTime = videoElement.currentTime || 0;
      const duration = videoElement.duration || this.currentSection.duration || 0;
      
      // Only save if there's actual watch time
      if (currentTime <= 0 || duration <= 0) {
        return;
      }

      // Use actual video currentTime for accurate progress
      const progressPercent = (currentTime / duration) * 100;
      const cappedProgress = Math.min(progressPercent, 100);
      const cappedWatchTime = Math.min(currentTime, duration);
      
      console.log('Saving Cloudinary progress:', {
        sectionId: this.currentSection.id,
        watchTime: cappedWatchTime,
        progress: cappedProgress
      });
      
      // Save to backend
      this.updateProgress(this.currentSection.id, cappedProgress, cappedWatchTime);
    } catch (e) {
      console.error('Error saving Cloudinary progress:', e);
    }
  }

  // Method to get current video time from HTML5 video element
  getCloudinaryVideoCurrentTime(): number {
    const videoElement = document.getElementById('cloudinary-video') as HTMLVideoElement;
    if (videoElement) {
      return videoElement.currentTime || 0;
    }
    return 0;
  }

  // Method to handle Cloudinary video play event
  onCloudinaryVideoPlay(): void {
    console.log('Cloudinary video started playing');
    this.isVideoPlaying = true;
    this.videoStartTime = Date.now();
    this.lastPlayTime = Date.now();
  }

  // Method to handle Cloudinary video pause event
  onCloudinaryVideoPause(): void {
    console.log('Cloudinary video paused');
    if (this.isVideoPlaying) {
      // Save progress when paused
      this.saveCloudinaryProgress();
    }
    this.isVideoPlaying = false;
  }

  // Method to handle Cloudinary video timeupdate event
  onCloudinaryVideoTimeUpdate(): void {
    if (!this.currentSection?.id || !this.isCloudinaryVideo) {
      return;
    }

    const videoElement = document.getElementById('cloudinary-video') as HTMLVideoElement;
    if (!videoElement || videoElement.paused) {
      return;
    }

    const currentTime = videoElement.currentTime || 0;
    
    // Update watch time to match video currentTime (for accurate tracking)
    if (currentTime > 0) {
      this.videoWatchTime = currentTime;
    }
  }

  // Method to handle Cloudinary video ended event
  onCloudinaryVideoEnded(): void {
    console.log('Cloudinary video ended');
    if (this.currentSection?.id) {
      this.markSectionCompleted(this.currentSection.id);
    }
    this.isVideoPlaying = false;
  }

  // Method to handle Cloudinary video loadedmetadata event
  onCloudinaryVideoLoaded(): void {
    const videoElement = document.getElementById('cloudinary-video') as HTMLVideoElement;
    if (videoElement && this.currentSection?.id) {
      const sectionId = this.currentSection.id;
      const progress = this.sectionProgressMap.get(sectionId);
      
      // Restore playback position if exists
      if (progress?.playbackPosition) {
        const startSeconds = this.timeSpanToSeconds(progress.playbackPosition);
        if (startSeconds > 0 && startSeconds < videoElement.duration) {
          videoElement.currentTime = startSeconds;
          console.log('Restored Cloudinary video position:', startSeconds);
        }
      }
    }
  }

  private startGoogleDriveTracking(section: Section): void {
    const sectionId = section.id;
    if (!sectionId || !section.duration) {
      console.warn('Cannot track Google Drive video - missing section ID or duration');
      return;
    }

    console.log('Starting Google Drive video tracking for section:', section.id);
    
    // Cleanup existing interval
    if (this.videoWatchInterval) {
      clearInterval(this.videoWatchInterval);
    }

    // Reset tracking state
    this.isVideoPlaying = false;
    this.videoStartTime = 0;
    this.lastPlayTime = 0;

    // Listen for iframe events to detect video play/pause
    // Note: Google Drive iframe doesn't expose play/pause events easily
    // So we'll use a different approach: only track when user interacts with video
    
    // Track watch time every 5 seconds, but only if video is playing
    this.videoWatchInterval = setInterval(() => {
      if (!this.currentSection?.id || this.currentSection.id !== sectionId) {
        return;
      }

      // Only track if video is actually playing
      if (!this.isVideoPlaying) {
        // Don't update progress if video is not playing
        return;
      }

      // Calculate elapsed time since video started playing
      if (this.videoStartTime === 0) {
        // Video just started playing
        this.videoStartTime = Date.now();
        this.lastPlayTime = Date.now();
        return;
      }

      // Calculate elapsed time since last check (only when playing)
      const now = Date.now();
      const elapsedSeconds = Math.floor((now - this.lastPlayTime) / 1000);
      this.lastPlayTime = now;
      
      // Add to accumulated watch time
      this.videoWatchTime += elapsedSeconds;
      
      // Calculate progress based on section duration (in seconds)
      const duration = section.duration; // Duration in seconds
      const progressPercent = duration > 0 ? (this.videoWatchTime / duration) * 100 : 0;
      
      // Cap at 100%
      const cappedProgress = Math.min(progressPercent, 100);
      const cappedWatchTime = Math.min(this.videoWatchTime, duration);
      
      // Only update if watch time > 0 (user actually watched)
      if (cappedWatchTime > 0) {
        console.log(`Google Drive progress - Section: ${sectionId}, WatchTime: ${cappedWatchTime}/${duration}s, Percent: ${cappedProgress.toFixed(2)}%`);
        
        // Update progress every 5 seconds
        this.updateProgress(sectionId, cappedProgress, cappedWatchTime);
        
        // Auto-complete if >= 80%
        if (cappedProgress >= 80) {
          const progress = this.sectionProgressMap.get(sectionId);
          if (progress && !progress.isCompleted) {
            console.log('Auto-marking Google Drive section as completed (>=80%)');
            this.markSectionCompleted(sectionId);
          }
        }
      }
    }, 5000); // Update every 5 seconds
  }

  // Method to mark video as playing (call when user interacts with video)
  markVideoAsPlaying(): void {
    if (!this.isVideoPlaying) {
      console.log('Video marked as playing');
      this.isVideoPlaying = true;
      if (this.videoStartTime === 0) {
        this.videoStartTime = Date.now();
      }
      this.lastPlayTime = Date.now();
    }
  }

  // Method to mark video as paused
  markVideoAsPaused(): void {
    if (this.isVideoPlaying) {
      console.log('Video marked as paused');
      // Save current progress before pausing
      if (this.currentSection?.id && this.isGoogleDriveVideo) {
        this.saveGoogleDriveProgress();
      }
      this.isVideoPlaying = false;
    }
  }

  onIframeLoad(): void {
    // When iframe loads, set up click listener to detect video interaction
    // Note: For Google Drive, we can't easily detect play/pause events
    // So we'll use click on iframe as indicator that user is interacting
    console.log('Video iframe loaded');
  }

  private saveGoogleDriveProgress(): void {
    if (!this.currentSection?.id || !this.isGoogleDriveVideo) {
      return;
    }

    try {
      // Only save if video was actually playing
      if (!this.isVideoPlaying && this.videoWatchTime === 0) {
        console.log('Skipping save - video was not played');
        return;
      }

      // Calculate total watch time (only accumulated time when playing)
      // videoWatchTime is already accumulated correctly
      
      // Calculate progress
      const duration = this.currentSection.duration || 0;
      const progressPercent = duration > 0 ? (this.videoWatchTime / duration) * 100 : 0;
      const cappedProgress = Math.min(progressPercent, 100);
      const cappedWatchTime = Math.min(this.videoWatchTime, duration);
      
      // Only save if there's actual watch time
      if (cappedWatchTime > 0) {
        console.log('Saving Google Drive progress:', {
          sectionId: this.currentSection.id,
          watchTime: cappedWatchTime,
          progress: cappedProgress
        });
        
        // Save to backend
        this.updateProgress(this.currentSection.id, cappedProgress, cappedWatchTime);
      }
      
      // Reset tracking state
      this.videoStartTime = 0;
      this.lastPlayTime = 0;
    } catch (e) {
      console.error('Error saving Google Drive progress:', e);
    }
  }

  private updateProgress(sectionId: number, progressPercent: number, currentTime: number): void {
    if (!this.currentCourse?.id || !this.currentLessonId || !this.currentUserId) {
      console.warn('Cannot update progress - missing data:', {
        courseId: this.currentCourse?.id,
        lessonId: this.currentLessonId,
        userId: this.currentUserId
      });
      return;
    }

    const levelId = this.filteredLevels.find(l => 
      l.lessons?.some(lesson => lesson.id === this.currentLessonId)
    )?.id;

    const playbackPosition = this.secondsToTimeSpan(currentTime);

    console.log('Updating progress API call:', {
      userId: this.currentUserId,
      courseId: this.currentCourse.id,
      lessonId: this.currentLessonId,
      sectionId: sectionId,
      progressPercent: progressPercent.toFixed(2),
      playbackPosition: playbackPosition
    });

    this.userProgressService.updateProgress({
      userId: this.currentUserId,
      courseId: this.currentCourse.id,
      levelId: levelId || null,
      lessonId: this.currentLessonId,
      sectionId: sectionId,
      progressPercent: progressPercent,
      playbackPosition: playbackPosition
    }).subscribe({
      next: (progress) => {
        console.log('Progress updated successfully:', progress);
        this.sectionProgressMap.set(sectionId, progress);
        
        // Auto-mark as completed if >= 80%
        if (progressPercent >= 80 && !progress.isCompleted) {
          console.log('Auto-marking section as completed (>=80%)');
          this.markSectionCompleted(sectionId);
        } else {
          // Only update course progress if not auto-completing (to avoid double update)
          // Update course progress
          this.updateCourseProgressFromLocal();
        }
        
        // Force UI update
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error updating progress:', err);
        if (err.error) {
          console.error('Error details:', err.error);
        }
      }
    });
  }

  private markSectionCompleted(sectionId: number): void {
    if (!this.currentUserId) {
      console.warn('Cannot mark section as completed - no user ID');
      return;
    }

    console.log('Marking section as completed:', sectionId);
    this.userProgressService.completeSection(this.currentUserId, sectionId).subscribe({
      next: () => {
        console.log('Section marked as completed successfully');
        // Update local map immediately
        const progress = this.sectionProgressMap.get(sectionId);
        if (progress) {
          progress.isCompleted = true;
          progress.progressPercent = 100;
          this.sectionProgressMap.set(sectionId, progress);
        } else {
          // If progress doesn't exist, create it
          if (this.currentCourse?.id && this.currentLessonId) {
            const levelId = this.filteredLevels.find(l => 
              l.lessons?.some(lesson => lesson.id === this.currentLessonId)
            )?.id;
            
            const newProgress: UserProgress = {
              id: 0,
              userId: this.currentUserId,
              courseId: this.currentCourse.id,
              levelId: levelId || null,
              lessonId: this.currentLessonId,
              sectionId: sectionId,
              isCompleted: true,
              progressPercent: 100,
              playbackPosition: null,
              startedAt: new Date().toISOString(),
              lastUpdated: new Date().toISOString(),
              completedAt: new Date().toISOString()
            };
            this.sectionProgressMap.set(sectionId, newProgress);
          }
        }
        
        // Update course progress immediately (this will recalculate percentage)
        this.updateCourseProgressFromLocal();
        
        // Reload course progress from API to ensure sync (after a delay to let local update finish)
        if (this.currentCourse?.id) {
          setTimeout(() => {
            this.loadCourseProgress();
          }, 200);
        }
        
        // Also reload section progress
        this.loadSectionProgress(sectionId);
        
        // Force UI update multiple times to ensure Angular detects changes
        this.cdr.markForCheck();
        this.cdr.detectChanges();
        
        setTimeout(() => {
          this.cdr.detectChanges();
        }, 100);
      },
      error: (err) => {
        console.error('Error completing section:', err);
        if (err.error) {
          console.error('Error details:', err.error);
        }
      }
    });
  }

  private loadSectionProgress(sectionId: number): void {
    if (!this.currentUserId) {
      console.warn('Cannot load section progress - no user ID');
      return;
    }

    console.log('Loading progress for section:', sectionId);
    this.userProgressService.getSectionProgress(this.currentUserId, sectionId).subscribe({
      next: (progress: any) => {
        console.log('Loaded section progress (raw):', progress);
        
        // Map from backend format (snake_case) to frontend model (camelCase)
        const mappedProgress: UserProgress = {
          id: progress.id || 0,
          userId: progress.user_Id || progress.userId,
          courseId: progress.course_Id || progress.courseId,
          levelId: progress.level_Id || progress.levelId || null,
          lessonId: progress.lesson_Id || progress.lessonId,
          sectionId: progress.section_Id || progress.sectionId,
          isCompleted: progress.is_Completed !== undefined ? progress.is_Completed : (progress.isCompleted || false),
          progressPercent: progress.progress_Percent || progress.progressPercent || 0,
          playbackPosition: progress.playback_Position || progress.playbackPosition || null,
          startedAt: progress.started_At || progress.startedAt || new Date().toISOString(),
          lastUpdated: progress.last_Updated || progress.lastUpdated || new Date().toISOString(),
          completedAt: progress.completed_At || progress.completedAt || null
        };
        
        console.log('Loaded section progress (mapped):', mappedProgress);
        const oldProgress = this.sectionProgressMap.get(sectionId);
        const wasCompleted = oldProgress?.isCompleted || false;
        
        this.sectionProgressMap.set(sectionId, mappedProgress);
        
        // If section just became completed, update course progress immediately
        if (mappedProgress.isCompleted && !wasCompleted) {
          console.log('Section just completed, updating course progress');
          this.updateCourseProgressFromLocal();
        } else {
          // Update course progress anyway
          this.updateCourseProgressFromLocal();
        }
        
        // Force UI update
        this.cdr.detectChanges();
      },
      error: (err) => {
        // Section has no progress yet, that's okay
        console.log('No progress found for section (this is normal for new sections):', sectionId);
      }
    });
  }

  private loadLessonProgress(lessonId: number): void {
    if (!this.currentUserId) {
      console.warn('Cannot load lesson progress - no user ID');
      return;
    }

    console.log('Loading progress for lesson:', lessonId);
    this.userProgressService.getLessonProgress(this.currentUserId, lessonId).subscribe({
      next: (progressList: any[]) => {
        console.log('Loaded lesson progress:', progressList.length, 'sections');
        progressList.forEach((progress: any) => {
          // Map from backend format (snake_case) to frontend model (camelCase)
          const mappedProgress: UserProgress = {
            id: progress.id || 0,
            userId: progress.user_Id || progress.userId,
            courseId: progress.course_Id || progress.courseId,
            levelId: progress.level_Id || progress.levelId || null,
            lessonId: progress.lesson_Id || progress.lessonId,
            sectionId: progress.section_Id || progress.sectionId,
            isCompleted: progress.is_Completed !== undefined ? progress.is_Completed : (progress.isCompleted || false),
            progressPercent: progress.progress_Percent || progress.progressPercent || 0,
            playbackPosition: progress.playback_Position || progress.playbackPosition || null,
            startedAt: progress.started_At || progress.startedAt || new Date().toISOString(),
            lastUpdated: progress.last_Updated || progress.lastUpdated || new Date().toISOString(),
            completedAt: progress.completed_At || progress.completedAt || null
          };
          
          if (mappedProgress.sectionId) {
            this.sectionProgressMap.set(mappedProgress.sectionId, mappedProgress);
          }
        });
        // Force UI update
        this.cdr.detectChanges();
        // Update course progress
        this.updateCourseProgressFromLocal();
      },
      error: (err) => {
        // No progress for this lesson yet
        console.log('No progress found for lesson (this is normal for new lessons):', lessonId);
      }
    });
  }

  getSectionProgress(sectionId: number): UserProgress | undefined {
    return this.sectionProgressMap.get(sectionId);
  }

  getSectionProgressPercent(sectionId: number): number {
    const progress = this.sectionProgressMap.get(sectionId);
    return progress?.progressPercent || 0;
  }

  isSectionCompleted(sectionId: number): boolean {
    const progress = this.sectionProgressMap.get(sectionId);
    return progress?.isCompleted || false;
  }

  private calculateTotalSections(): void {
    const previousTotal = this.totalSections;
    this.totalSections = 0;
    
    // Count from allSectionsCache (most reliable - sections loaded from API)
    this.allSectionsCache.forEach((sections, lessonId) => {
      if (sections && sections.length > 0) {
        this.totalSections += sections.length;
        console.log(`Lesson ${lessonId} has ${sections.length} sections (from cache)`);
      }
    });
    
    // Also count from lessons if cache doesn't have all sections
    // This is a fallback for lessons that haven't been loaded yet
    this.filteredLevels.forEach(level => {
      if (level.lessons) {
        level.lessons.forEach(lesson => {
          if (lesson.id && !this.allSectionsCache.has(lesson.id)) {
            // If not in cache, try to count from lesson.sections
            if (lesson.sections && lesson.sections.length > 0) {
              this.totalSections += lesson.sections.length;
              console.log(`Lesson ${lesson.id} has ${lesson.sections.length} sections (from level data)`);
            }
          }
        });
      }
    });
    
    console.log('Total sections calculated:', {
      total: this.totalSections,
      previous: previousTotal,
      fromCache: this.allSectionsCache.size,
      cacheDetails: Array.from(this.allSectionsCache.entries()).map(([id, sections]) => ({
        lessonId: id,
        sectionCount: sections.length
      }))
    });
  }

  private loadCourseProgress(): void {
    if (!this.currentCourse?.id || !this.currentUserId) {
      return;
    }

    console.log('Loading course progress for course:', this.currentCourse.id);
    this.userProgressService.getCourseProgress(this.currentUserId, this.currentCourse.id).subscribe({
      next: (courseProgress: any) => {
        console.log('Course progress loaded:', courseProgress);
        
        // Update progress map with all details from API
        // Map from backend format (snake_case) to frontend model (camelCase)
        if (courseProgress.details && Array.isArray(courseProgress.details)) {
          courseProgress.details.forEach((p: any) => {
            if (p.section_Id) {
              const mappedProgress: UserProgress = {
                id: p.id || 0,
                userId: p.user_Id,
                courseId: p.course_Id,
                levelId: p.level_Id || null,
                lessonId: p.lesson_Id,
                sectionId: p.section_Id,
                isCompleted: p.is_Completed || false, // Map from snake_case to camelCase
                progressPercent: p.progress_Percent || 0,
                playbackPosition: p.playback_Position || null,
                startedAt: p.started_At || new Date().toISOString(),
                lastUpdated: p.last_Updated || new Date().toISOString(),
                completedAt: p.completed_At || null
              };
              
              this.sectionProgressMap.set(p.section_Id, mappedProgress);
              console.log('Mapped progress for section', p.section_Id, ':', {
                isCompleted: mappedProgress.isCompleted,
                progressPercent: mappedProgress.progressPercent
              });
            }
          });
          console.log('Updated progress map with', courseProgress.details.length, 'progress records');
        }
        
        // Recalculate from local map to ensure accuracy
        // This will use the updated sectionProgressMap
        this.updateCourseProgressFromLocal();
      },
      error: (err) => {
        console.error('Error loading course progress:', err);
        // Calculate from local progress map as fallback
        this.updateCourseProgressFromLocal();
      }
    });
  }

  private updateCourseProgressFromLocal(): void {
    // Always recalculate total sections to ensure accuracy
    this.calculateTotalSections();

    if (this.totalSections === 0) {
      console.warn('Cannot calculate progress: totalSections is 0', {
        allSectionsCacheSize: this.allSectionsCache.size,
        filteredLevelsCount: this.filteredLevels.length
      });
      // Don't reset to 0 if we already have a progress value
      if (this.courseProgressPercent === 0) {
        this.cdr.detectChanges();
      }
      return;
    }

    this.completedSections = 0;
    this.sectionProgressMap.forEach((progress) => {
      if (progress.isCompleted) {
        this.completedSections++;
      }
    });

    const newProgressPercent = (this.completedSections / this.totalSections) * 100;
    const oldPercent = this.courseProgressPercent;
    
    // Only update if the new value is valid
    if (!isNaN(newProgressPercent) && isFinite(newProgressPercent)) {
      this.courseProgressPercent = newProgressPercent;
    } else {
      console.error('Invalid progress calculation:', {
        completed: this.completedSections,
        total: this.totalSections,
        newPercent: newProgressPercent
      });
      return;
    }
    
    console.log('Course progress updated:', {
      completed: this.completedSections,
      total: this.totalSections,
      oldPercent: oldPercent.toFixed(2) + '%',
      newPercent: this.courseProgressPercent.toFixed(2) + '%',
      progressMapSize: this.sectionProgressMap.size,
      allSectionsCacheSize: this.allSectionsCache.size,
      completedSectionsList: Array.from(this.sectionProgressMap.entries())
        .filter(([_, p]) => p.isCompleted)
        .map(([id, _]) => id)
    });
    
    // Force UI update multiple times to ensure Angular detects the change
    this.cdr.markForCheck();
    this.cdr.detectChanges();
    
    // Also update after a short delay
    setTimeout(() => {
      this.cdr.detectChanges();
    }, 50);
  }

  getCourseProgressPercent(): number {
    return Math.round(this.courseProgressPercent);
  }

  getCourseProgressStrokeDashoffset(): number {
    // Calculate stroke-dashoffset for SVG circle
    // Full circle circumference = 2 * π * r = 2 * π * 54 ≈ 339.292
    const circumference = 2 * Math.PI * 54; // r = 54
    const offset = circumference - (this.courseProgressPercent / 100) * circumference;
    return offset;
  }


  // ================================================================
  //                     LOAD COURSE DATA
  // ================================================================

  loadCourseData(): void {
    this.loading = true;
    this.courseService.getFirstCourseWithDetails().subscribe({
      next: (courseData) => {
        if (courseData) {
          this.currentCourse = {
            id: courseData.id,
            title: courseData.title,
            description: courseData.description || '',
            thumbnail: courseData.thumbnail || '',
            created_At: new Date()
          };

          this.levels = courseData.levels || [];
          
          // Lọc levels theo selectedLevelId nếu có
          if (this.selectedLevelId) {
            this.filteredLevels = this.levels.filter(level => level.id === this.selectedLevelId);
          } else {
            this.filteredLevels = this.levels; // Nếu không có levelId, hiển thị tất cả
          }
          
          this.lessons = [];

          // Chỉ lấy lessons từ filteredLevels
          this.filteredLevels.forEach(level => {
            if (level.lessons) this.lessons.push(...level.lessons);
          });
          this.loadLessonMetadataForLevels();

          // Tính tổng số sections
          this.calculateTotalSections();

          this.selectInitialLesson();

          // Load course progress
          if (this.currentCourse.id && this.currentUserId) {
            this.loadCourseProgress();
          }

          this.loading = false;
        } else {
          this.loading = false;
        }
      },
      error: () => this.loadCoursesList()
    });
  }

  loadCoursesList(): void {
    this.courseService.getAll().subscribe({
      next: (courses) => {
        if (courses && courses.length > 0) {
          this.currentCourse = courses[0];
          this.loadCourseDetails(courses[0].id);
        } else {
          this.loading = false;
        }
      },
      error: () => (this.loading = false)
    });
  }

  loadFromCheckSeed(): void {
    this.courseService.getFullCourseStructure(1).subscribe({
      next: (data: any) => {
        if (data && data.courses && data.courses.length > 0) {
          const courseData = data.courses[0];
          this.currentCourse = {
            id: courseData.id,
            title: courseData.title,
            description: '',
            thumbnail: '',
            created_At: new Date()
          };

          this.levels = courseData.levels || [];
          
          // Lọc levels theo selectedLevelId nếu có
          if (this.selectedLevelId) {
            this.filteredLevels = this.levels.filter(level => level.id === this.selectedLevelId);
          } else {
            this.filteredLevels = this.levels; // Nếu không có levelId, hiển thị tất cả
          }
          
          this.lessons = [];

          // Chỉ lấy lessons từ filteredLevels
          this.filteredLevels.forEach((level: Level) => {
            if (level.lessons) this.lessons.push(...level.lessons);
          });

          this.selectInitialLesson();

          this.loading = false;
        } else {
          this.loading = false;
        }
      },
      error: () => (this.loading = false)
    });
  }

  loadCourseDetails(courseId: number): void {
    this.courseService.getCourseWithDetails(courseId).subscribe({
      next: (courseData) => {
        this.currentCourse = {
          id: courseData.id,
          title: courseData.title,
          description: courseData.description || '',
          thumbnail: courseData.thumbnail || '',
          created_At: new Date()
        };

        this.levels = courseData.levels || [];
        
        // Lọc levels theo selectedLevelId nếu có
        if (this.selectedLevelId) {
          this.filteredLevels = this.levels.filter(level => level.id === this.selectedLevelId);
        } else {
          this.filteredLevels = this.levels; // Nếu không có levelId, hiển thị tất cả
        }

        this.lessons = [];
        // Chỉ lấy lessons từ filteredLevels
        this.filteredLevels.forEach(level => {
          if (level.lessons) this.lessons.push(...level.lessons);
        });
        this.loadLessonMetadataForLevels();

        this.selectInitialLesson();
        this.loading = false;
      },
      error: () => this.loadFromCheckSeed()
    });
  }

  // ================================================================
  //                     SECTIONS HANDLER
  // ================================================================

  loadSections(lessonId: number, targetSectionId?: number): void {
    this.currentLessonId = lessonId;
    this.loadVocabularies(lessonId);
    this.loadLessonNote(lessonId);

    // Load progress for this lesson
    this.loadLessonProgress(lessonId);

    // Kiểm tra cache trước
    const cachedSections = this.allSectionsCache.get(lessonId);
    if (cachedSections) {
      this.sections = cachedSections;
      // Recalculate total sections when new sections are loaded
      this.calculateTotalSections();
      
      if (cachedSections.length > 0) {
        if (targetSectionId) {
          const targetSection = cachedSections.find(s => s.id === targetSectionId);
          if (targetSection) {
            this.selectSection(targetSection);
          } else {
            this.selectSection(cachedSections[0]);
          }
        } else {
          this.selectSection(cachedSections[0]);
        }
      } else {
        this.currentSection = null;
        this.videoEmbedUrl = null;
      }
      return;
    }

    // Nếu chưa có trong cache, load từ API
    this.sectionService.getByLessonId(lessonId).subscribe({
      next: (sections) => {
        this.sections = sections;
        // Cache sections
        this.allSectionsCache.set(lessonId, sections);
        
        // Recalculate total sections when new sections are loaded
        this.calculateTotalSections();
        
        // Update course progress if needed
        if (this.totalSections > 0) {
          this.updateCourseProgressFromLocal();
        }

        if (sections.length > 0) {
          if (targetSectionId) {
            const targetSection = sections.find(s => s.id === targetSectionId);
            if (targetSection) {
              this.selectSection(targetSection);
            } else {
              this.selectSection(sections[0]);
            }
          } else {
            this.selectSection(sections[0]);
          }
        } else {
          this.currentSection = null;
          this.videoEmbedUrl = null;
        }
      },
      error: () => {
        this.sections = [];
        this.currentSection = null;
        this.videoEmbedUrl = null;
      }
    });
  }

  getSectionsForLesson(lesson: Lesson): Section[] {
    if (this.currentLessonId === lesson.id) return this.sections;
    return lesson.sections || [];
  }

  onLessonClick(lesson: Lesson): void {
    if (lesson.id === undefined) return; // bảo vệ nếu id undefined

    if (this.currentLessonId === lesson.id) {
      // Nếu click lại lesson đang mở → reset
      this.currentLessonId = 0;
      this.sections = [];
      this.currentSection = null;
      this.videoEmbedUrl = null;
    } else {
      // Load sections cho lesson mới
      this.currentLessonId = lesson.id;
      this.loadSections(lesson.id);
    }
  }
  Starttest(lessonId?: number): void {
    if (lessonId == null) return;

    // Chuyển hướng tới trang start-test với ID của lesson
    this.router.navigate(['/users/start-test/lesson', lessonId]);
 }

  // ================================================================
  //                     SECTION NAVIGATION
  // ================================================================

  /**
   * Lấy tất cả sections từ tất cả lessons, sắp xếp theo thứ tự
   * Sử dụng cache và load từ API nếu cần
   */
  getAllSectionsSorted(): Array<{ section: Section; lessonId: number }> {
    const allSections: Array<{ section: Section; lessonId: number }> = [];
    
    // Lấy tất cả lessons đã sắp xếp từ filteredLevels
    const sortedLessons: Lesson[] = [];
    this.filteredLevels.forEach(level => {
      if (level.lessons && level.lessons.length > 0) {
        const sortedLevelLessons = [...level.lessons].sort((a, b) => 
          (a.sort_Order || 0) - (b.sort_Order || 0)
        );
        sortedLessons.push(...sortedLevelLessons);
      }
    });

    // Duyệt qua từng lesson theo thứ tự
    sortedLessons.forEach(lesson => {
      if (lesson.id === undefined) return; // bỏ qua lesson không có id

      // Ưu tiên lấy từ cache
      const cachedSections = this.allSectionsCache.get(lesson.id);
      let sectionsToUse = cachedSections && cachedSections.length > 0
        ? cachedSections
        : lesson.sections || [];

      // Sắp xếp sections theo sort_Order
      const sortedSections = [...sectionsToUse].sort((a, b) => (a.sort_Order || 0) - (b.sort_Order || 0));

      sortedSections.forEach(section => {
        if (lesson.id !== undefined) {  // bảo vệ id không undefined
          allSections.push({ section, lessonId: lesson.id });
        }
      });
    });

    return allSections;
  }

  /**
   * Tìm section trước đó
   */
  getPreviousSection(): Section | null {
    if (!this.currentSection) return null;

    const allSections = this.getAllSectionsSorted();
    const currentIndex = allSections.findIndex(
      item => item.section.id === this.currentSection!.id
    );

    if (currentIndex > 0) {
      return allSections[currentIndex - 1].section;
    }

    return null;
  }

  /**
   * Tìm section tiếp theo
   */
  getNextSection(): Section | null {
    if (!this.currentSection) return null;

    const allSections = this.getAllSectionsSorted();
    const currentIndex = allSections.findIndex(
      item => item.section.id === this.currentSection!.id
    );

    if (currentIndex < allSections.length - 1) {
      return allSections[currentIndex + 1].section;
    }

    return null;
  }

  /**
   * Kiểm tra có section trước đó không
   */
  hasPreviousSection(): boolean {
    return this.getPreviousSection() !== null;
  }

  /**
   * Kiểm tra có section tiếp theo không
   */
  hasNextSection(): boolean {
    return this.getNextSection() !== null;
  }

  /**
   * Kiểm tra có phải là section cuối cùng của lesson hiện tại không
   */
  isLastSectionOfCurrentLesson(): boolean {
    if (!this.currentSection || !this.currentLessonId) return false;
    
    // Lấy tất cả sections của lesson hiện tại
    const currentLessonSections = this.sections.sort((a, b) => (a.sort_Order || 0) - (b.sort_Order || 0));
    
    if (currentLessonSections.length === 0) return false;
    
    // Lấy section cuối cùng của lesson
    const lastSection = currentLessonSections[currentLessonSections.length - 1];
    
    // Kiểm tra xem section hiện tại có phải là section cuối cùng không
    return this.currentSection.id === lastSection.id;
  }

  /**
   * Kiểm tra có thể chuyển sang test không
   */
  canGoToTest(): boolean {
    return this.isLastSectionOfCurrentLesson() && this.currentLessonId > 0;
  }

  /**
   * Chuyển đến section trước đó
   */
  goToPreviousSection(): void {
    if (!this.currentSection) return;

    const allSections = this.getAllSectionsSorted();
    const currentIndex = allSections.findIndex(
      item => item.section.id === this.currentSection!.id
    );

    if (currentIndex > 0) {
      const previousItem = allSections[currentIndex - 1];
      const previousSection = previousItem.section;
      
      // Nếu section trước đó thuộc lesson khác, cần load lesson đó trước
      if (previousItem.lessonId !== this.currentLessonId) {
        this.loadSections(previousItem.lessonId, previousSection.id);
      } else {
        // Nếu cùng lesson, chỉ cần select
        this.selectSection(previousSection);
      }
    }
  }

  /**
   * Chuyển đến section tiếp theo hoặc test
   */
  goToNextSection(): void {
    if (!this.currentSection) return;

    // Kiểm tra xem có phải section cuối cùng của lesson không
    if (this.isLastSectionOfCurrentLesson()) {
      // Chuyển sang test của lesson hiện tại
      this.goToTest(this.currentLessonId);
      return;
    }

    // Nếu không phải section cuối cùng, chuyển đến section tiếp theo
    const allSections = this.getAllSectionsSorted();
    const currentIndex = allSections.findIndex(
      item => item.section.id === this.currentSection!.id
    );

    if (currentIndex < allSections.length - 1) {
      const nextItem = allSections[currentIndex + 1];
      const nextSection = nextItem.section;
      
      // Nếu section tiếp theo thuộc lesson khác, cần load lesson đó trước
      if (nextItem.lessonId !== this.currentLessonId) {
        this.loadSections(nextItem.lessonId, nextSection.id);
      } else {
        // Nếu cùng lesson, chỉ cần select
        this.selectSection(nextSection);
      }
    }
  }

  /**
   * Chuyển đến trang test của lesson
   */
  goToTest(lessonId: number): void {
    if (!lessonId || lessonId <= 0) {
      console.error('Invalid lessonId:', lessonId);
      return;
    }
    
    // Chuyển hướng đến trang test với lessonId
    this.router.navigate(['/users/start-test/lesson', lessonId]);
  }

  /**
   * Kiểm tra xem có phải là lesson cuối cùng trong level không
   */
  isLastLessonInLevel(lessonId: number | undefined, level: Level): boolean {
    if (!lessonId || !level.lessons || level.lessons.length === 0) return false;
    
    // Sắp xếp lessons theo sort_Order
    const sortedLessons = [...level.lessons].sort((a, b) => (a.sort_Order || 0) - (b.sort_Order || 0));
    
    // Lấy lesson cuối cùng
    const lastLesson = sortedLessons[sortedLessons.length - 1];
    
    return lastLesson?.id === lessonId;
  }

  /**
   * Kiểm tra xem level có lessons không
   */
  hasLessonsInLevel(level: Level): boolean {
    return !!(level.lessons && level.lessons.length > 0);
  }

  /**
   * Chuyển đến trang final test của level
   */
  goToFinalTest(levelId: number | undefined): void {
    if (!levelId) return;
    // TODO: Gắn router để chuyển hướng sang trang final test
    this.router.navigate(['/users/start-test/level', levelId]);
    // Ví dụ: this.router.navigate(['/final-test'], { queryParams: { levelId: levelId } });
  }

  // ================================================================
  //                     ACCORDION UI
  // ================================================================

  private initAccordion(): void {
    const lessons = document.querySelectorAll(".lesson");

    lessons.forEach((lesson) => {
      const btn = lesson.querySelector(".lesson-btn");
      const content = lesson.querySelector(".lesson-content");
      const icon = lesson.querySelector(".icon");
      
      if (!btn || !content || !icon) return;

      btn.addEventListener("click", () => {
        const isCurrentlyOpen = content instanceof HTMLElement && 
                               content.style.maxHeight && 
                               parseInt(content.style.maxHeight) > 0;

        lessons.forEach((item) => {
          if (item !== lesson) {
            const otherContent = item.querySelector(".lesson-content") as HTMLElement;
            const otherIcon = item.querySelector(".icon") as HTMLElement;
            const otherBtn = item.querySelector(".lesson-btn") as HTMLElement;
            
            if (otherContent && otherIcon && otherBtn) {
              const open = parseInt(otherContent.style.maxHeight || '0') > 0;

              if (open) {
                otherContent.style.maxHeight = "0";
                otherIcon.textContent = "expand_more";
                otherBtn.classList.remove("text-[#212529]", "dark:text-white");
                otherBtn.classList.add("text-gray-600", "dark:text-gray-300");
              }
            }
          }
        });

        if (content instanceof HTMLElement && icon instanceof HTMLElement) {
          if (!isCurrentlyOpen) {
            content.style.maxHeight = content.scrollHeight + "px";
            icon.textContent = "expand_less";
            btn.classList.remove("text-gray-600", "dark:text-gray-300");
            btn.classList.add("text-[#212529]", "dark:text-white");
          } else {
            content.style.maxHeight = "0";
            icon.textContent = "expand_more";
            btn.classList.remove("text-[#212529]", "dark:text-white");
            btn.classList.add("text-gray-600", "dark:text-gray-300");
          }
        }
      });
    });

    window.addEventListener("resize", () => {
      lessons.forEach((lesson) => {
        const content = lesson.querySelector(".lesson-content") as HTMLElement;
        if (content) {
          const open = parseInt(content.style.maxHeight || '0') > 0;
          if (open) {
            content.style.maxHeight = content.scrollHeight + "px";
          }
        }
      });
    });
  }
}
