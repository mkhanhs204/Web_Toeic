import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Course } from '../../../core/models/course.model';
import { Level } from '../../../core/models/level.model';
import { Lesson } from '../../../core/models/lesson.model';
import { Section } from '../../../core/models/section.model';
import { QuestionGroupUpsertDto, TestDto, ToeicTestUpsertDto } from '../../../core/models/test.model';
import { CourseService } from '../../../core/services/course.service';
import { SectionService } from '../../../core/services/section.service';
import { MediaService } from '../../../core/services/media.service';
import { TestService } from '../../../core/services/test.service';
import { StageGroup, groupLevelsIntoStages } from '../../../core/utils/stage-grouping.util';
import { UploadWorkflowNavComponent } from './upload-workflow-nav.component';
import { ToeicGroupBuilderComponent } from '../testmanager/toeic-group-builder/toeic-group-builder.component';

@Component({
  standalone: true,
  selector: 'app-admin-upload-videos',
  imports: [CommonModule, FormsModule, RouterModule, UploadWorkflowNavComponent, ToeicGroupBuilderComponent],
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
  savingAll = false;
  notice = '';
  noticeType: 'ok' | 'err' = 'ok';

  // Embedded Lesson Quiz Builder state
  lessonQuizzes: TestDto[] = [];
  loadingQuizzes = false;
  savingQuiz = false;
  uploadingQuizPdf = false;
  editingQuizId: number | null = null;
  quizTitle = '';
  quizTimeLimit = 15;
  quizPassScore: number | null = null;
  quizDescription = '';
  quizDocumentUrl = '';
  quizQuestionGroups: QuestionGroupUpsertDto[] = [ToeicGroupBuilderComponent.createEmptyGroup(1, 5)];

  private initialLevelId = 0;
  private initialLessonId = 0;

  constructor(
    private courseService: CourseService,
    private sectionService: SectionService,
    private mediaService: MediaService,
    private testService: TestService,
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
    this.loadLessonQuizzes();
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
    this.loadLessonQuizzes();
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

  saveAllVideos(): void {
    const sectionsToSave = this.currentSections.filter((s) => !!s.id);
    if (sectionsToSave.length === 0) {
      this.showNotice('Bài học này chưa có phần Video nào để lưu.', 'err');
      return;
    }

    if (sectionsToSave.some((s) => !s.title?.trim())) {
      this.showNotice('Tên phần học không được để trống.', 'err');
      return;
    }

    this.savingAll = true;
    forkJoin(sectionsToSave.map((sec) => this.sectionService.update(sec.id!, sec))).subscribe({
      next: () => {
        this.savingAll = false;
        this.showNotice(`Đã lưu toàn bộ ${sectionsToSave.length} phần Video của bài học.`);
        this.autoPreviewFirstVideo();
      },
      error: (err) => {
        this.savingAll = false;
        this.showNotice(err?.error?.message || 'Lưu toàn bộ Video thất bại.', 'err');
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

  // ================================================================
  // EMBEDDED LESSON QUIZ BUILDER
  // ================================================================

  get selectedLessonTitle(): string {
    const ls = (this.lessonsByLevel[this.selectedLevelId] || []).find((l) => l.id === this.selectedLessonId);
    return ls?.title || '';
  }

  loadLessonQuizzes(keepQuizId?: number | null): void {
    if (!this.selectedLessonId) {
      this.lessonQuizzes = [];
      this.startNewLessonQuiz();
      return;
    }

    this.loadingQuizzes = true;
    this.testService.getByLesson(this.selectedLessonId).subscribe({
      next: (list) => {
        this.lessonQuizzes = list || [];
        this.loadingQuizzes = false;
        const targetId = keepQuizId && this.lessonQuizzes.some((q) => q.id === keepQuizId)
          ? keepQuizId
          : this.lessonQuizzes[0]?.id;

        if (targetId) {
          this.selectLessonQuizForEdit(targetId);
        } else {
          this.startNewLessonQuiz();
        }
      },
      error: () => {
        this.lessonQuizzes = [];
        this.loadingQuizzes = false;
        this.startNewLessonQuiz();
      }
    });
  }

  startNewLessonQuiz(): void {
    this.editingQuizId = null;
    this.quizTitle = this.selectedLessonTitle ? `Quiz — ${this.selectedLessonTitle}` : '';
    this.quizTimeLimit = 15;
    this.quizPassScore = null;
    this.quizDescription = '';
    this.quizDocumentUrl = '';
    this.quizQuestionGroups = [ToeicGroupBuilderComponent.createEmptyGroup(1, 5)];
  }

  selectLessonQuizForEdit(testId: number): void {
    this.loadingQuizzes = true;
    this.testService.getToeicTest(testId).subscribe({
      next: (toeic) => {
        this.editingQuizId = toeic.id;
        this.quizTitle = toeic.title || '';
        this.quizTimeLimit = toeic.timeLimitMinutes || 15;
        this.quizPassScore = toeic.passScore ?? null;
        this.quizDescription = toeic.description || '';
        this.quizDocumentUrl = toeic.documentUrl || '';
        this.quizQuestionGroups = (toeic.questionGroups && toeic.questionGroups.length > 0)
          ? toeic.questionGroups.map((g, gi) => ({
              partNumber: g.partNumber,
              skill: g.skill,
              title: g.title || `Part ${g.partNumber}`,
              directions: g.directions || '',
              passageContent: g.passageContent || '',
              audioUrl: g.audioUrl || '',
              imageUrl: g.imageUrl || '',
              transcript: g.transcript || '',
              sortOrder: g.sortOrder || (gi + 1),
              questions: (g.questions || []).map((q, qi) => ({
                questionNumber: q.questionNumber || (qi + 1),
                questionType: q.questionType || 'SingleChoice',
                questionText: q.questionText || '',
                audioUrl: q.audioUrl || '',
                imageUrl: q.imageUrl || '',
                explanation: q.explanation || '',
                answers: (q.answers || []).map((a) => ({
                  optionLabel: a.optionLabel,
                  answerText: a.answerText,
                  isCorrect: a.isCorrect
                }))
              }))
            }))
          : [ToeicGroupBuilderComponent.createEmptyGroup(1, 5)];
        this.loadingQuizzes = false;
      },
      error: () => {
        this.loadingQuizzes = false;
        this.showNotice('Không tải được chi tiết Quiz để sửa.', 'err');
      }
    });
  }

  uploadQuizPdf(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.uploadingQuizPdf = true;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: (res) => {
        this.quizDocumentUrl = res.relativePath || res.url;
        this.uploadingQuizPdf = false;
        input.value = '';
      },
      error: (err) => {
        this.uploadingQuizPdf = false;
        this.showNotice(err?.error?.message || 'Upload file PDF thất bại.', 'err');
        input.value = '';
      }
    });
  }

  saveLessonQuiz(): void {
    if (!this.selectedLessonId) {
      this.showNotice('Vui lòng chọn Bài học trước khi lưu Quiz.', 'err');
      return;
    }

    if (!this.quizTitle.trim()) {
      this.showNotice('Vui lòng nhập Tên bài Quiz.', 'err');
      return;
    }

    for (const grp of this.quizQuestionGroups) {
      if (!grp.questions || grp.questions.length === 0) {
        this.showNotice(`Nhóm Part ${grp.partNumber} chưa có câu hỏi nào.`, 'err');
        return;
      }
      for (const q of grp.questions) {
        if (q.questionType === 'FillInBlank') {
          if (!q.answers?.some((a) => a.isCorrect && a.answerText?.trim())) {
            this.showNotice(`Câu ${q.questionNumber} (Điền từ) chưa nhập đáp án đúng.`, 'err');
            return;
          }
        } else if (!q.answers || q.answers.length < 2 || !q.answers.some((a) => a.isCorrect)) {
          this.showNotice(`Câu ${q.questionNumber} (Trắc nghiệm) cần ít nhất 2 lựa chọn và 1 đáp án đúng.`, 'err');
          return;
        }
      }
    }

    const payload: ToeicTestUpsertDto = {
      courseId: this.selectedCourseId > 0 ? this.selectedCourseId : null,
      levelId: this.selectedLevelId > 0 ? this.selectedLevelId : null,
      lessonId: this.selectedLessonId,
      title: this.quizTitle.trim(),
      description: this.quizDescription.trim() || undefined,
      documentUrl: this.quizDocumentUrl.trim() || undefined,
      examType: 'Toeic',
      testType: 'LessonPractice',
      timeLimitMinutes: Number(this.quizTimeLimit) || 15,
      passScore: this.quizPassScore || null,
      isPublished: true,
      questionGroups: this.quizQuestionGroups
    };

    this.savingQuiz = true;
    const req$ = this.editingQuizId
      ? this.testService.updateToeicTest(this.editingQuizId, payload)
      : this.testService.createToeicTest(payload);

    req$.subscribe({
      next: (saved) => {
        this.savingQuiz = false;
        this.showNotice(this.editingQuizId
          ? `Đã cập nhật Quiz "${saved.title}".`
          : `Đã tạo Quiz "${saved.title}" cho bài học này.`);
        this.loadLessonQuizzes(saved.id);
      },
      error: (err) => {
        this.savingQuiz = false;
        this.showNotice(err?.error?.errors?.[0] || err?.error?.message || 'Lưu Quiz thất bại.', 'err');
      }
    });
  }

  deleteLessonQuiz(quiz: TestDto): void {
    if (!quiz.id) return;
    if (!confirm(`Xóa bài Quiz "${quiz.title}"?`)) return;

    this.testService.delete(quiz.id).subscribe({
      next: () => {
        this.showNotice(`Đã xóa Quiz "${quiz.title}".`);
        this.loadLessonQuizzes();
      },
      error: (err) => this.showNotice(err?.error?.message || 'Xóa Quiz thất bại.', 'err')
    });
  }
}
