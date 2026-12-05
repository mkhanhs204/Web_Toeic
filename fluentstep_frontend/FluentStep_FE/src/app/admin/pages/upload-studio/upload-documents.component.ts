import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { Course } from '../../../core/models/course.model';
import { Level } from '../../../core/models/level.model';
import { Lesson } from '../../../core/models/lesson.model';
import { Section } from '../../../core/models/section.model';
import { TestDto } from '../../../core/models/test.model';
import { CourseService } from '../../../core/services/course.service';
import { SectionService } from '../../../core/services/section.service';
import { TestService } from '../../../core/services/test.service';
import { MediaService } from '../../../core/services/media.service';
import { StageGroup, groupLevelsIntoStages } from '../../../core/utils/stage-grouping.util';
import { UploadWorkflowNavComponent } from './upload-workflow-nav.component';

@Component({
  standalone: true,
  selector: 'app-admin-upload-documents',
  imports: [CommonModule, FormsModule, RouterModule, UploadWorkflowNavComponent],
  templateUrl: './upload-documents.component.html'
})
export class AdminUploadDocumentsComponent implements OnInit {
  docTargetMode: 'lessons' | 'tests' = 'lessons';

  courses: Course[] = [];
  selectedCourseId = 0;

  levels: Level[] = [];
  stageGroups: StageGroup<Level>[] = [];
  lessonsByLevel: Record<number, Lesson[]> = {};
  sectionsByLesson: Record<number, Section[]> = {};
  allTests: TestDto[] = [];

  selectedStageKey = '';
  selectedLevelId = 0;
  selectedLessonId = 0;
  onlyMissingPdf = false;
  testStageFilter = 'ALL';

  newDocSection = {
    title: '',
    document_Url: '',
    theory_Content: '',
    sort_Order: 1
  };

  previewTitle = '';
  previewRawUrl = '';
  previewSafeUrl: SafeResourceUrl | null = null;

  loading = false;
  busyKey: string | null = null;
  notice = '';
  noticeType: 'ok' | 'err' = 'ok';

  private initialLevelId = 0;
  private initialLessonId = 0;

  constructor(
    private courseService: CourseService,
    private sectionService: SectionService,
    private testService: TestService,
    private mediaService: MediaService,
    private sanitizer: DomSanitizer,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    const q = this.route.snapshot.queryParamMap;
    const qCourse = Number(q.get('courseId'));
    this.initialLevelId = Number(q.get('levelId')) || 0;
    this.initialLessonId = Number(q.get('lessonId')) || 0;
    if (q.get('tab') === 'tests') {
      this.docTargetMode = 'tests';
    }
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

    this.testService.getAll().subscribe({
      next: (tests) => {
        this.allTests = tests || [];
      },
      error: () => {}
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
    this.resetNewDocSection();
    this.autoPreviewFirstPdf();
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
    this.resetNewDocSection();
    this.autoPreviewFirstPdf();
  }

  onToggleMissingPdfFilter(): void {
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
    if (!this.onlyMissingPdf) return list;
    return list.filter((ls) => {
      const secs = ls.id ? (this.sectionsByLesson[ls.id] || []) : [];
      return secs.length === 0 || secs.every((s) => !s.document_Url?.trim());
    });
  }

  get currentSections(): Section[] {
    return this.selectedLessonId ? (this.sectionsByLesson[this.selectedLessonId] || []) : [];
  }

  get totalSectionsCount(): number {
    return Object.values(this.sectionsByLesson).flat().length;
  }

  get sectionsWithPdfCount(): number {
    return Object.values(this.sectionsByLesson)
      .flat()
      .filter((s) => !!s.document_Url?.trim()).length;
  }

  get filteredTests(): TestDto[] {
    const courseLevelIds = new Set(this.levels.map((l) => l.id).filter(Boolean));
    let list = this.allTests.filter(
      (t) => t.course_Id === this.selectedCourseId || (t.level_Id && courseLevelIds.has(t.level_Id))
    );
    if (this.testStageFilter !== 'ALL') {
      const stage = this.stageGroups.find((s) => s.key === this.testStageFilter);
      const ids = new Set(stage?.modules.map((m) => m.level.id).filter(Boolean) || []);
      list = list.filter((t) => t.level_Id && ids.has(t.level_Id));
    }
    return list;
  }

  getLevelTitle(levelId?: number): string {
    return this.levels.find((l) => l.id === levelId)?.title || 'Đề kiểm tra';
  }

  getLessonPdfLabel(ls: Lesson): string {
    const secs = ls.id ? (this.sectionsByLesson[ls.id] || []) : [];
    const done = secs.filter((s) => !!s.document_Url?.trim()).length;
    return `Day ${ls.dayNumber || 1} — ${ls.title} (${done}/${secs.length} PDF)`;
  }

  jumpToNextMissingPdfLesson(): void {
    const allOrdered: { levelId: number; lessonId: number }[] = [];
    for (const lv of this.levels) {
      if (!lv.id) continue;
      for (const ls of this.lessonsByLevel[lv.id] || []) {
        if (!ls.id) continue;
        const secs = this.sectionsByLesson[ls.id] || [];
        if (secs.length === 0 || secs.every((s) => !s.document_Url?.trim())) {
          allOrdered.push({ levelId: lv.id, lessonId: ls.id });
        }
      }
    }
    if (allOrdered.length === 0) {
      this.showNotice('Tất cả các bài học trong khóa đều đã có tài liệu PDF!');
      return;
    }
    const curIdx = allOrdered.findIndex((x) => x.lessonId === this.selectedLessonId);
    const next = allOrdered[(curIdx + 1) % allOrdered.length];
    this.onlyMissingPdf = false;
    this.applySelection(next.levelId, next.lessonId);
  }

  private resetNewDocSection(): void {
    this.newDocSection = {
      title: '',
      document_Url: '',
      theory_Content: '',
      sort_Order: this.currentSections.length + 1
    };
  }

  private autoPreviewFirstPdf(): void {
    const first = this.currentSections.find((s) => !!s.document_Url?.trim());
    if (first) {
      this.previewPdf(first.title, first.document_Url);
    } else {
      this.clearPreview();
    }
  }

  clearPreview(): void {
    this.previewTitle = '';
    this.previewRawUrl = '';
    this.previewSafeUrl = null;
  }

  previewPdf(title: string, rawUrl?: string): void {
    const trimmed = (rawUrl || '').trim();
    if (!trimmed) {
      this.showNotice('Mục này chưa có link hoặc file PDF để xem trước.', 'err');
      return;
    }
    this.previewTitle = title || 'Xem trước Tài liệu PDF';
    this.previewRawUrl = trimmed;
    const embedUrl = this.mediaService.toEmbedUrl(trimmed);
    this.previewSafeUrl = this.sanitizer.bypassSecurityTrustResourceUrl(embedUrl);
  }

  // ===============================
  // LESSON SECTION PDF UPLOAD & SAVE
  // ===============================
  onUploadSectionPdfFile(event: Event, sec: Section): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file || !sec.id) return;

    const key = `sec-upload-${sec.id}`;
    this.busyKey = key;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: (res) => {
        sec.document_Url = res.url;
        this.sectionService.update(sec.id!, sec).subscribe({
          next: () => {
            this.busyKey = null;
            input.value = '';
            this.showNotice(`Đã upload và lưu PDF "${file.name}" cho "${sec.title}".`);
            this.previewPdf(sec.title, sec.document_Url);
          },
          error: (err) => {
            this.busyKey = null;
            this.showNotice(err?.error?.message || 'Upload xong nhưng lưu vào Section thất bại.', 'err');
          }
        });
      },
      error: (err) => {
        this.busyKey = null;
        this.showNotice(err?.error?.message || 'Tải file PDF thất bại (tối đa 25 MB).', 'err');
      }
    });
  }

  saveSectionDocument(sec: Section): void {
    if (!sec.id) return;
    this.busyKey = `sec-save-${sec.id}`;
    this.sectionService.update(sec.id, sec).subscribe({
      next: () => {
        this.busyKey = null;
        this.showNotice(`Đã lưu tài liệu PDF cho "${sec.title}".`);
        if (sec.document_Url?.trim()) {
          this.previewPdf(sec.title, sec.document_Url);
        }
      },
      error: (err) => {
        this.busyKey = null;
        this.showNotice(err?.error?.message || 'Lưu tài liệu thất bại.', 'err');
      }
    });
  }

  onUploadNewDocSectionFile(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.busyKey = 'new-doc-upload';
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: (res) => {
        this.busyKey = null;
        input.value = '';
        this.newDocSection.document_Url = res.url;
        if (!this.newDocSection.title.trim()) {
          this.newDocSection.title = file.name.replace(/\.pdf$/i, '');
        }
        this.showNotice(`Đã tải lên "${file.name}". Bấm "+ Tạo phần Tài liệu" để gắn vào bài học.`);
        this.previewPdf(this.newDocSection.title, res.url);
      },
      error: (err) => {
        this.busyKey = null;
        this.showNotice(err?.error?.message || 'Upload PDF thất bại.', 'err');
      }
    });
  }

  addDocumentSection(): void {
    if (!this.selectedLessonId || !this.newDocSection.title.trim()) {
      this.showNotice('Vui lòng chọn bài học và nhập tên tài liệu.', 'err');
      return;
    }
    const payload: Section = {
      lesson_Id: this.selectedLessonId,
      title: this.newDocSection.title.trim(),
      video_Url: '',
      document_Url: this.newDocSection.document_Url.trim(),
      theory_Content: this.newDocSection.theory_Content.trim(),
      duration: 600,
      sort_Order: Number(this.newDocSection.sort_Order) || (this.currentSections.length + 1)
    };
    this.busyKey = 'new-doc-save';
    this.sectionService.create(payload).subscribe({
      next: () => {
        this.busyKey = null;
        this.showNotice(`Đã thêm phần tài liệu "${payload.title}".`);
        this.loadCourseDetails(this.selectedCourseId);
      },
      error: (err) => {
        this.busyKey = null;
        this.showNotice(err?.error?.message || 'Thêm phần tài liệu thất bại.', 'err');
      }
    });
  }

  // ===============================
  // TEST PDF UPLOAD & SAVE
  // ===============================
  onUploadTestPdfFile(event: Event, test: TestDto): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file || !test.id) return;

    this.busyKey = `test-upload-${test.id}`;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: (res) => {
        test.documentUrl = res.url;
        input.value = '';
        this.persistTestDocumentUrl(test, `Đã upload & lưu PDF "${file.name}" cho đề "${test.title}".`);
      },
      error: (err) => {
        this.busyKey = null;
        this.showNotice(err?.error?.message || 'Upload PDF đề thi thất bại.', 'err');
      }
    });
  }

  saveTestDocument(test: TestDto): void {
    if (!test.id) return;
    this.busyKey = `test-save-${test.id}`;
    this.persistTestDocumentUrl(test, `Đã lưu link PDF cho đề "${test.title}".`);
  }

  private persistTestDocumentUrl(test: TestDto, successMessage: string): void {
    this.testService.getDetails(test.id).subscribe({
      next: (details) => {
        const updatedPayload = {
          ...details,
          title: details.title || test.title,
          description: details.description ?? test.description ?? '',
          documentUrl: (test.documentUrl || '').trim() || undefined,
          questions: details.questions || []
        };
        this.testService.update(test.id, updatedPayload).subscribe({
          next: () => {
            this.busyKey = null;
            this.showNotice(successMessage);
            if (test.documentUrl?.trim()) {
              this.previewPdf(test.title, test.documentUrl);
            }
          },
          error: (err) => {
            this.busyKey = null;
            this.showNotice(err?.error?.message || 'Lưu PDF vào Đề thi thất bại.', 'err');
          }
        });
      },
      error: (err) => {
        this.busyKey = null;
        this.showNotice(err?.error?.message || 'Không tải được thông tin đề thi để cập nhật.', 'err');
      }
    });
  }
}
