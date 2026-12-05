import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Course } from '../../../core/models/course.model';
import { Level } from '../../../core/models/level.model';
import { Lesson } from '../../../core/models/lesson.model';
import { Section } from '../../../core/models/section.model';
import { CourseService } from '../../../core/services/course.service';
import { SectionService } from '../../../core/services/section.service';
import { MediaService } from '../../../core/services/media.service';
import { StageGroup, groupLevelsIntoStages } from '../../../core/utils/stage-grouping.util';
import { UploadWorkflowNavComponent } from './upload-workflow-nav.component';

@Component({
  standalone: true,
  selector: 'app-admin-upload-videos',
  imports: [CommonModule, FormsModule, RouterModule, UploadWorkflowNavComponent],
  templateUrl: './upload-videos.component.html'
})
export class AdminUploadVideosComponent implements OnInit {
  courses: Course[] = [];
  selectedCourseId = 0;

  levels: Level[] = [];
  stageGroups: StageGroup<Level>[] = [];
  lessonsByLevel: Record<number, Lesson[]> = {};
  sectionsByLesson: Record<number, Section[]> = {};

  selectedStageKey = '';
  selectedLevelId = 0;
  selectedLessonId = 0;
  onlyMissingVideo = false;

  newSection = {
    title: '',
    video_Url: '',
    duration: 900,
    sort_Order: 1
  };

  previewTitle = '';
  previewRawUrl = '';
  previewSafeUrl: SafeResourceUrl | null = null;
  previewIsDirectVideo = false;

  loading = false;
  savingSectionId: number | 'new' | null = null;
  notice = '';
  noticeType: 'ok' | 'err' = 'ok';

  private initialLevelId = 0;
  private initialLessonId = 0;

  constructor(
    private courseService: CourseService,
    private sectionService: SectionService,
    private mediaService: MediaService,
    private sanitizer: DomSanitizer,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const q = this.route.snapshot.queryParamMap;
    const qCourse = Number(q.get('courseId'));
    this.initialLevelId = Number(q.get('levelId')) || 0;
    this.initialLessonId = Number(q.get('lessonId')) || 0;
    this.loadCourses(qCourse > 0 ? qCourse : undefined);
  }

  private showNotice(msg: string, type: 'ok' | 'err' = 'ok'): void {
    this.notice = msg;
    this.noticeType = type;
  }

  loadCourses(keepCourseId?: number): void {
    this.loading = true;
    this.courseService.getAll().subscribe({
      next: (list) => {
        this.courses = list || [];
        if (keepCourseId && this.courses.some((c) => c.id === keepCourseId)) {
          this.selectedCourseId = keepCourseId;
        } else if (!this.selectedCourseId && this.courses.length > 0) {
          this.selectedCourseId = this.courses[0].id;
        }
        if (this.selectedCourseId > 0) {
          this.loadCourseDetails(this.selectedCourseId);
        } else {
          this.loading = false;
        }
      },
      error: () => {
        this.loading = false;
        this.showNotice('Không tải được danh sách khóa học.', 'err');
      }
    });
  }

  onCourseChange(): void {
    this.selectedStageKey = '';
    this.selectedLevelId = 0;
    this.selectedLessonId = 0;
    this.clearPreview();
    if (this.selectedCourseId > 0) {
      this.loadCourseDetails(this.selectedCourseId);
    }
  }

  loadCourseDetails(courseId: number): void {
    this.loading = true;
    this.lessonsByLevel = {};
    this.sectionsByLesson = {};

    this.courseService.getCourseWithDetails(courseId).subscribe({
      next: (detail) => {
        const rawLevels: any[] = detail?.levels || [];
        this.levels = rawLevels
          .map((lv) => ({
            id: lv.id,
            course_Id: courseId,
            title: lv.title,
            description: lv.description || '',
            difficulty: lv.difficulty ?? 1,
            targetScore: lv.targetScore ?? lv.target_Score,
            sort_Order: lv.sort_Order ?? 0,
            is_Active: true
          }))
          .sort((a, b) => a.sort_Order - b.sort_Order);

        for (const lv of rawLevels) {
          this.lessonsByLevel[lv.id] = (lv.lessons || [])
            .map((ls: any) => ({
              id: ls.id,
              level_Id: lv.id,
              title: ls.title,
              dayNumber: ls.dayNumber ?? 1,
              skill: ls.skill || 'Grammar',
              estimatedMinutes: ls.estimatedMinutes ?? 30,
              sort_Order: ls.sort_Order ?? 0
            }))
            .sort((a: Lesson, b: Lesson) => (a.sort_Order || a.dayNumber || 0) - (b.sort_Order || b.dayNumber || 0));

          for (const ls of lv.lessons || []) {
            this.sectionsByLesson[ls.id] = (ls.sections || [])
              .map((s: any) => ({
                id: s.id,
                lesson_Id: ls.id,
                title: s.title,
                video_Url: s.video_Url || '',
                document_Url: s.document_Url || '',
                theory_Content: s.theory_Content || '',
                sort_Order: s.sort_Order ?? 0,
                duration: s.duration ?? 900
              }))
              .sort((a: Section, b: Section) => a.sort_Order - b.sort_Order);
          }
        }

        this.stageGroups = groupLevelsIntoStages(this.levels);

        const targetLevelId =
          this.initialLevelId ||
          (this.levels.some((l) => l.id === this.selectedLevelId) ? this.selectedLevelId : 0) ||
          this.stageGroups[0]?.modules[0]?.level.id ||
          0;
        const targetLessonId = this.initialLessonId || this.selectedLessonId;
        this.initialLevelId = 0;
        this.initialLessonId = 0;

        this.applySelection(targetLevelId, targetLessonId);
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.showNotice('Không tải được chi tiết khóa học.', 'err');
      }
    });
  }

  private applySelection(levelId: number, lessonId?: number): void {
    this.selectedLevelId = levelId;
    const ownerStage = this.stageGroups.find((st) => st.modules.some((m) => m.level.id === levelId));
    this.selectedStageKey = ownerStage?.key || this.stageGroups[0]?.key || '';

    const lessons = this.filteredLessonsInLevel;
    if (lessonId && lessons.some((l) => l.id === lessonId)) {
      this.selectedLessonId = lessonId;
    } else {
      this.selectedLessonId = lessons[0]?.id || 0;
    }
    this.resetNewSection();
    this.autoPreviewFirstVideo();
  }

  onStageChange(): void {
    const st = this.stageGroups.find((s) => s.key === this.selectedStageKey);
    const firstLevelId = st?.modules[0]?.level.id || 0;
    this.applySelection(firstLevelId);
  }

  onLevelChange(): void {
    this.applySelection(this.selectedLevelId);
  }

  onLessonChange(): void {
    this.resetNewSection();
    this.autoPreviewFirstVideo();
  }

  onToggleMissingFilter(): void {
    const list = this.filteredLessonsInLevel;
    if (list.length > 0 && !list.some((l) => l.id === this.selectedLessonId)) {
      this.selectedLessonId = list[0].id!;
      this.onLessonChange();
    }
  }

  get currentStageModules() {
    return this.stageGroups.find((s) => s.key === this.selectedStageKey)?.modules || [];
  }

  get filteredLessonsInLevel(): Lesson[] {
    const list = this.lessonsByLevel[this.selectedLevelId] || [];
    if (!this.onlyMissingVideo) return list;
    return list.filter((ls) => {
      const secs = ls.id ? (this.sectionsByLesson[ls.id] || []) : [];
      return secs.length === 0 || secs.some((s) => !s.video_Url?.trim());
    });
  }

  get currentSections(): Section[] {
    return this.selectedLessonId ? (this.sectionsByLesson[this.selectedLessonId] || []) : [];
  }

  get totalSectionsCount(): number {
    return Object.values(this.sectionsByLesson).flat().length;
  }

  get sectionsWithVideoCount(): number {
    return Object.values(this.sectionsByLesson)
      .flat()
      .filter((s) => !!s.video_Url?.trim()).length;
  }

  getLessonVideoLabel(ls: Lesson): string {
    const secs = ls.id ? (this.sectionsByLesson[ls.id] || []) : [];
    const done = secs.filter((s) => !!s.video_Url?.trim()).length;
    return `Day ${ls.dayNumber || 1} — ${ls.title} (${done}/${secs.length} video)`;
  }

  jumpToNextMissingVideoLesson(): void {
    const allOrdered: { levelId: number; lessonId: number }[] = [];
    for (const lv of this.levels) {
      if (!lv.id) continue;
      for (const ls of this.lessonsByLevel[lv.id] || []) {
        if (!ls.id) continue;
        const secs = this.sectionsByLesson[ls.id] || [];
        if (secs.length === 0 || secs.some((s) => !s.video_Url?.trim())) {
          allOrdered.push({ levelId: lv.id, lessonId: ls.id });
        }
      }
    }
    if (allOrdered.length === 0) {
      this.showNotice('Tuyệt vời! Tất cả các phần học trong khóa đều đã có Video.');
      return;
    }
    const curIdx = allOrdered.findIndex((x) => x.lessonId === this.selectedLessonId);
    const next = allOrdered[(curIdx + 1) % allOrdered.length];
    this.onlyMissingVideo = false;
    this.applySelection(next.levelId, next.lessonId);
  }

  private resetNewSection(): void {
    this.newSection = {
      title: '',
      video_Url: '',
      duration: 900,
      sort_Order: this.currentSections.length + 1
    };
  }

  private autoPreviewFirstVideo(): void {
    const first = this.currentSections.find((s) => !!s.video_Url?.trim());
    if (first) {
      this.previewVideo(first.title, first.video_Url);
    } else {
      this.clearPreview();
    }
  }

  clearPreview(): void {
    this.previewTitle = '';
    this.previewRawUrl = '';
    this.previewSafeUrl = null;
    this.previewIsDirectVideo = false;
  }

  previewVideo(title: string, rawUrl?: string): void {
    const trimmed = (rawUrl || '').trim();
    if (!trimmed) {
      this.showNotice('Phần học này chưa có link video để xem trước.', 'err');
      return;
    }
    this.previewTitle = title || 'Xem trước Video';
    this.previewRawUrl = trimmed;

    // Direct MP4/WebM/Cloudinary video
    if (/\.(mp4|webm|ogg)(\?.*)?$/i.test(trimmed) || trimmed.includes('res.cloudinary.com')) {
      this.previewIsDirectVideo = true;
      this.previewSafeUrl = null;
      return;
    }

    this.previewIsDirectVideo = false;
    const embedUrl = this.toVideoEmbedUrl(trimmed);
    this.previewSafeUrl = this.sanitizer.bypassSecurityTrustResourceUrl(embedUrl);
  }

  private toVideoEmbedUrl(url: string): string {
    // YouTube watch?v= or youtu.be/
    const ytMatch = url.match(/(?:youtube\.com\/watch\?v=|youtu\.be\/|youtube\.com\/embed\/)([a-zA-Z0-9_-]{11})/);
    if (ytMatch?.[1]) {
      return `https://www.youtube.com/embed/${ytMatch[1]}`;
    }
    return this.mediaService.toEmbedUrl(url);
  }

  saveSectionVideo(sec: Section): void {
    if (!sec.id) return;
    this.savingSectionId = sec.id;
    this.sectionService.update(sec.id, sec).subscribe({
      next: () => {
        this.savingSectionId = null;
        this.showNotice(`Đã lưu link Video cho "${sec.title}".`);
        if (sec.video_Url?.trim()) {
          this.previewVideo(sec.title, sec.video_Url);
        }
      },
      error: (err) => {
        this.savingSectionId = null;
        this.showNotice(err?.error?.message || 'Lưu Video thất bại.', 'err');
      }
    });
  }

  addVideoSection(): void {
    if (!this.selectedLessonId || !this.newSection.title.trim()) {
      this.showNotice('Vui lòng chọn bài học và nhập tên phần Video mới.', 'err');
      return;
    }
    const payload: Section = {
      lesson_Id: this.selectedLessonId,
      title: this.newSection.title.trim(),
      video_Url: this.newSection.video_Url.trim(),
      document_Url: '',
      theory_Content: '',
      duration: Number(this.newSection.duration) || 900,
      sort_Order: Number(this.newSection.sort_Order) || (this.currentSections.length + 1)
    };
    this.savingSectionId = 'new';
    this.sectionService.create(payload).subscribe({
      next: () => {
        this.savingSectionId = null;
        this.showNotice(`Đã thêm phần Video "${payload.title}".`);
        this.loadCourseDetails(this.selectedCourseId);
      },
      error: (err) => {
        this.savingSectionId = null;
        this.showNotice(err?.error?.message || 'Thêm phần Video thất bại.', 'err');
      }
    });
  }

  deleteSection(sec: Section): void {
    if (!sec.id) return;
    if (!confirm(`Xóa phần học "${sec.title}"?`)) return;
    this.sectionService.delete(sec.id).subscribe({
      next: () => {
        this.showNotice(`Đã xóa phần học "${sec.title}".`);
        this.loadCourseDetails(this.selectedCourseId);
      },
      error: (err) => this.showNotice(err?.error?.message || 'Xóa phần học thất bại.', 'err')
    });
  }

  goUploadPdfForCurrentLesson(): void {
    this.router.navigate(['/admin/upload/documents'], {
      queryParams: {
        courseId: this.selectedCourseId,
        levelId: this.selectedLevelId,
        lessonId: this.selectedLessonId
      }
    });
  }
}
