import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Course } from '../../../core/models/course.model';
import { Level } from '../../../core/models/level.model';
import { Lesson, LessonVocabulary, LessonVocabularyUpsert } from '../../../core/models/lesson.model';
import { Section } from '../../../core/models/section.model';
import { TestDto } from '../../../core/models/test.model';
import { CourseService } from '../../../core/services/course.service';
import { LevelService } from '../../../core/services/level.service';
import { LessonService } from '../../../core/services/lesson.service';
import { SectionService } from '../../../core/services/section.service';
import { TestService } from '../../../core/services/test.service';
import { MediaService } from '../../../core/services/media.service';
import { StageGroup, groupLevelsIntoStages } from '../../../core/utils/stage-grouping.util';

@Component({
  standalone: true,
  selector: 'app-admin-content-hub',
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './content-hub.component.html'
})
export class AdminContentHubComponent implements OnInit {
  courses: Course[] = [];
  selectedCourseId = 0;

  levels: Level[] = [];
  stageGroups: StageGroup<Level>[] = [];
  lessonsByLevel: Record<number, Lesson[]> = {};
  sectionsByLesson: Record<number, Section[]> = {};
  allTests: TestDto[] = [];

  expandedStageKey: string | null = null;
  expandedLevelId: number | null = null;
  selectedLevel: Level | null = null;
  selectedLesson: Lesson | null = null;
  activeTab: 'sections' | 'vocabs' | 'tests' = 'sections';

  searchQuery = '';
  skillFilter = 'ALL';
  onlyMissingMedia = false;

  readonly skillOptions = ['Grammar', 'Vocabulary', 'Listening', 'Reading', 'General'];

  loading = false;
  seeding = false;
  uploadingKey: string | null = null;
  notice = '';
  noticeType: 'ok' | 'err' = 'ok';

  // Quick add modals / forms
  showNewCourseForm = false;
  newCourseForm = { title: '', description: '', thumbnail: 'toeic.png' };

  showNewLevelForm = false;
  newLevelForm = { title: '', description: '', targetScore: 300, difficulty: 1, sort_Order: 1 };

  addingLessonForLevelId: number | null = null;
  newLessonForm = { title: '', dayNumber: 1, skill: 'Grammar', estimatedMinutes: 30 };

  newSectionForm: Section = this.emptySection(0, 1);

  // Flashcards state for selectedLesson
  vocabularies: LessonVocabulary[] = [];
  vocabLoading = false;
  editingVocabId: number | null = null;
  vocabForm: LessonVocabularyUpsert = this.emptyVocabForm(1);

  constructor(
    private courseService: CourseService,
    private levelService: LevelService,
    private lessonService: LessonService,
    private sectionService: SectionService,
    private testService: TestService,
    private mediaService: MediaService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCourses();
  }

  private showNotice(msg: string, type: 'ok' | 'err' = 'ok') {
    this.notice = msg;
    this.noticeType = type;
  }

  private emptySection(lessonId: number, sortOrder: number): Section {
    return {
      lesson_Id: lessonId,
      title: '',
      video_Url: '',
      document_Url: '',
      theory_Content: '',
      sort_Order: sortOrder,
      duration: 900
    };
  }

  private emptyVocabForm(sortOrder: number): LessonVocabularyUpsert {
    return {
      word: '',
      phonetic: '',
      partOfSpeech: 'noun',
      meaningVi: '',
      exampleSentence: '',
      audioUrl: '',
      sortOrder
    };
  }

  loadCourses(keepCourseId?: number): void {
    this.loading = true;
    this.courseService.getAll().subscribe({
      next: list => {
        this.courses = list || [];
        if (keepCourseId && this.courses.some(c => c.id === keepCourseId)) {
          this.selectedCourseId = keepCourseId;
        } else if (!this.selectedCourseId && this.courses.length > 0) {
          this.selectedCourseId = this.courses[0].id;
        }
        if (this.selectedCourseId > 0) {
          this.loadCourseTree(this.selectedCourseId);
        } else {
          this.loading = false;
        }
      },
      error: () => {
        this.loading = false;
        this.showNotice('Không tải được danh sách khóa học từ Backend.', 'err');
      }
    });
  }

  onCourseChange(): void {
    this.selectedLesson = null;
    this.selectedLevel = null;
    this.expandedStageKey = null;
    this.expandedLevelId = null;
    if (this.selectedCourseId > 0) {
      this.loadCourseTree(this.selectedCourseId);
    }
  }

  loadCourseTree(courseId: number): void {
    this.loading = true;
    this.lessonsByLevel = {};
    this.sectionsByLesson = {};

    this.courseService.getCourseWithDetails(courseId).subscribe({
      next: detail => {
        const rawLevels: any[] = detail?.levels || [];
        this.levels = rawLevels
          .map(lv => ({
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
          const lessons: Lesson[] = (lv.lessons || [])
            .map((ls: any) => ({
              id: ls.id,
              level_Id: lv.id,
              title: ls.title,
              dayNumber: ls.dayNumber ?? 1,
              skill: ls.skill || 'Grammar',
              estimatedMinutes: ls.estimatedMinutes ?? 25,
              sort_Order: ls.sort_Order ?? 0
            }))
            .sort((a: Lesson, b: Lesson) => (a.sort_Order || a.dayNumber || 0) - (b.sort_Order || b.dayNumber || 0));

          this.lessonsByLevel[lv.id] = lessons;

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
                duration: s.duration ?? 0
              }))
              .sort((a: Section, b: Section) => a.sort_Order - b.sort_Order);
          }
        }

        this.stageGroups = groupLevelsIntoStages(this.levels);

        if (!this.expandedStageKey && this.stageGroups.length > 0) {
          this.expandedStageKey = this.stageGroups[0].key;
        }
        if (!this.expandedLevelId && this.levels.length > 0 && this.levels[0].id) {
          this.expandedLevelId = this.levels[0].id;
        }

        // Re-sync selectedLesson reference if it still exists
        if (this.selectedLesson?.id) {
          const found = this.findLessonById(this.selectedLesson.id);
          if (found) {
            this.selectedLesson = found.lesson;
            this.selectedLevel = found.level;
            this.newSectionForm = this.emptySection(found.lesson.id!, (this.sectionsByLesson[found.lesson.id!]?.length ?? 0) + 1);
          } else if (this.levels.length > 0 && this.levels[0].id) {
            const firstLessons = this.lessonsByLevel[this.levels[0].id] || [];
            if (firstLessons.length > 0) {
              this.selectLesson(this.levels[0], firstLessons[0]);
            }
          }
        } else if (this.levels.length > 0 && this.levels[0].id) {
          const firstLessons = this.lessonsByLevel[this.levels[0].id] || [];
          if (firstLessons.length > 0) {
            this.selectLesson(this.levels[0], firstLessons[0]);
          }
        }

        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.showNotice('Không tải được chi tiết khóa học.', 'err');
      }
    });

    this.testService.getAll().subscribe({
      next: tests => {
        this.allTests = tests || [];
      },
      error: () => {}
    });
  }

  private findLessonById(lessonId: number): { level: Level; lesson: Lesson } | null {
    for (const lv of this.levels) {
      if (!lv.id) continue;
      const found = (this.lessonsByLevel[lv.id] || []).find(l => l.id === lessonId);
      if (found) return { level: lv, lesson: found };
    }
    return null;
  }

  // ===============================
  // STATS & FILTERS
  // ===============================
  get totalLessonsCount(): number {
    return Object.values(this.lessonsByLevel).reduce((sum, list) => sum + list.length, 0);
  }

  get totalSectionsCount(): number {
    return Object.values(this.sectionsByLesson).reduce((sum, list) => sum + list.length, 0);
  }

  get sectionsWithVideoCount(): number {
    return Object.values(this.sectionsByLesson)
      .flat()
      .filter(s => !!s.video_Url?.trim()).length;
  }

  get sectionsWithPdfCount(): number {
    return Object.values(this.sectionsByLesson)
      .flat()
      .filter(s => !!s.document_Url?.trim()).length;
  }

  getFilteredLessons(levelId: number): Lesson[] {
    const list = this.lessonsByLevel[levelId] || [];
    const q = this.searchQuery.trim().toLowerCase();
    return list.filter(l => {
      if (this.skillFilter !== 'ALL' && (l.skill || '').toLowerCase() !== this.skillFilter.toLowerCase()) {
        return false;
      }
      if (this.onlyMissingMedia) {
        const secs = l.id ? (this.sectionsByLesson[l.id] || []) : [];
        const missing = secs.length === 0 || secs.some(s => !s.video_Url?.trim());
        if (!missing) return false;
      }
      if (!q) return true;
      return (
        l.title.toLowerCase().includes(q) ||
        `day ${l.dayNumber || ''}`.includes(q) ||
        (l.skill || '').toLowerCase().includes(q)
      );
    });
  }

  getLevelTests(levelId?: number): TestDto[] {
    if (!levelId) return [];
    return this.allTests.filter(t => t.level_Id === levelId && !t.lesson_Id);
  }

  getLessonTests(lessonId?: number): TestDto[] {
    if (!lessonId) return [];
    return this.allTests.filter(t => t.lesson_Id === lessonId);
  }

  getLessonMediaStats(lessonId?: number): { total: number; videos: number; pdfs: number } {
    const secs = lessonId ? (this.sectionsByLesson[lessonId] || []) : [];
    return {
      total: secs.length,
      videos: secs.filter(s => !!s.video_Url?.trim()).length,
      pdfs: secs.filter(s => !!s.document_Url?.trim()).length
    };
  }

  get selectedSections(): Section[] {
    if (!this.selectedLesson?.id) return [];
    return this.sectionsByLesson[this.selectedLesson.id] || [];
  }

  getStageLessonCount(stage: StageGroup<Level>): number {
    return stage.modules.reduce((sum, m) => sum + (m.level.id ? (this.lessonsByLevel[m.level.id]?.length || 0) : 0), 0);
  }

  getModuleMediaStats(levelId?: number): { total: number; videos: number; pdfs: number } {
    if (!levelId) return { total: 0, videos: 0, pdfs: 0 };
    const lessons = this.lessonsByLevel[levelId] || [];
    let total = 0;
    let videos = 0;
    let pdfs = 0;
    for (const ls of lessons) {
      const secs = ls.id ? (this.sectionsByLesson[ls.id] || []) : [];
      total += secs.length;
      videos += secs.filter(s => !!s.video_Url?.trim()).length;
      pdfs += secs.filter(s => !!s.document_Url?.trim()).length;
    }
    return { total, videos, pdfs };
  }

  toggleStage(stageKey: string): void {
    this.expandedStageKey = this.expandedStageKey === stageKey ? null : stageKey;
    if (this.expandedStageKey) {
      const st = this.stageGroups.find(s => s.key === stageKey);
      const firstModId = st?.modules[0]?.level.id ?? null;
      if (firstModId && !st?.modules.some(m => m.level.id === this.expandedLevelId)) {
        this.expandedLevelId = firstModId;
      }
    }
  }

  toggleLevel(levelId?: number): void {
    if (!levelId) return;
    this.expandedLevelId = this.expandedLevelId === levelId ? null : levelId;
  }

  selectLesson(level: Level, lesson: Lesson): void {
    this.selectedLevel = level;
    this.selectedLesson = lesson;
    this.expandedLevelId = level.id ?? null;
    const ownerStage = this.stageGroups.find(st => st.modules.some(m => m.level.id === level.id));
    if (ownerStage) {
      this.expandedStageKey = ownerStage.key;
    }
    this.newSectionForm = this.emptySection(lesson.id!, (this.sectionsByLesson[lesson.id!]?.length ?? 0) + 1);
    if (lesson.id) {
      this.loadVocabularies(lesson.id);
    }
  }

  // ===============================
  // SEED DRIVE OUTLINE
  // ===============================
  seedDriveOutline(): void {
    if (!confirm('Đồng bộ cấu trúc 3 Chặng × 8 Học phần (Ngữ pháp/Reading • Từ vựng • Listening) chuẩn Google Drive? Mọi Video/PDF bạn đã nhập sẽ được giữ nguyên và bài mẫu cũ không liên quan sẽ được dọn sạch.')) {
      return;
    }
    this.seeding = true;
    this.courseService.seedDriveOutline().subscribe({
      next: res => {
        this.seeding = false;
        const msg = res?.message || 'Đã khởi tạo xong các đầu mục chuẩn Google Drive!';
        this.showNotice(msg, 'ok');
        this.loadCourses(res?.courseId || this.selectedCourseId);
      },
      error: err => {
        this.seeding = false;
        this.showNotice(err?.error?.message || 'Khởi tạo đầu mục thất bại. Hãy chắc chắn bạn đã đăng nhập quyền Admin.', 'err');
      }
    });
  }

  // ===============================
  // COURSE & LEVEL QUICK CREATE
  // ===============================
  createCourse(): void {
    if (!this.newCourseForm.title.trim()) return;
    this.courseService.create({
      title: this.newCourseForm.title.trim(),
      description: this.newCourseForm.description.trim(),
      thumbnail: this.newCourseForm.thumbnail.trim() || 'toeic.png'
    }).subscribe({
      next: created => {
        this.showNewCourseForm = false;
        this.newCourseForm = { title: '', description: '', thumbnail: 'toeic.png' };
        this.showNotice(`Đã tạo khóa học "${created.title}".`);
        this.loadCourses(created.id);
      },
      error: err => this.showNotice(err?.error?.message || 'Tạo khóa học thất bại.', 'err')
    });
  }

  openNewLevelForm(stage?: StageGroup<Level>): void {
    this.showNewLevelForm = true;
    if (stage) {
      this.newLevelForm = {
        title: `${stage.badge} • `,
        description: '',
        targetScore: stage.targetScore,
        difficulty: stage.difficulty,
        sort_Order: this.levels.length + 1
      };
    } else {
      this.newLevelForm = {
        title: '',
        description: '',
        targetScore: 300,
        difficulty: 1,
        sort_Order: this.levels.length + 1
      };
    }
  }

  createLevel(): void {
    if (!this.selectedCourseId || !this.newLevelForm.title.trim()) return;
    const payload: Level = {
      course_Id: this.selectedCourseId,
      title: this.newLevelForm.title.trim(),
      description: this.newLevelForm.description.trim(),
      difficulty: Number(this.newLevelForm.difficulty) || 1,
      targetScore: Number(this.newLevelForm.targetScore) || 300,
      sort_Order: Number(this.newLevelForm.sort_Order) || (this.levels.length + 1),
      is_Active: true
    };
    this.levelService.create(payload).subscribe({
      next: created => {
        this.showNewLevelForm = false;
        this.showNotice(`Đã thêm chặng "${created.title}".`);
        this.loadCourseTree(this.selectedCourseId);
      },
      error: err => this.showNotice(err?.error?.message || 'Tạo chặng thất bại.', 'err')
    });
  }

  // ===============================
  // LESSON CRUD
  // ===============================
  openAddLesson(levelId: number): void {
    this.addingLessonForLevelId = levelId;
    const existing = this.lessonsByLevel[levelId] || [];
    const maxDay = existing.reduce((m, l) => Math.max(m, l.dayNumber || 0), 0);
    this.newLessonForm = {
      title: '',
      dayNumber: maxDay + 1,
      skill: 'Grammar',
      estimatedMinutes: 30
    };
  }

  createLesson(level: Level): void {
    if (!level.id || !this.newLessonForm.title.trim()) return;
    const existing = this.lessonsByLevel[level.id] || [];
    const payload: Lesson = {
      level_Id: level.id,
      title: this.newLessonForm.title.trim(),
      dayNumber: Number(this.newLessonForm.dayNumber) || 1,
      skill: this.newLessonForm.skill,
      estimatedMinutes: Number(this.newLessonForm.estimatedMinutes) || 30,
      sort_Order: existing.length + 1
    };
    this.lessonService.create(payload).subscribe({
      next: created => {
        this.addingLessonForLevelId = null;
        this.showNotice(`Đã tạo bài học "${created.title}".`);
        this.selectedLesson = created;
        this.loadCourseTree(this.selectedCourseId);
      },
      error: err => this.showNotice(err?.error?.message || 'Tạo bài học thất bại.', 'err')
    });
  }

  saveSelectedLesson(): void {
    if (!this.selectedLesson?.id) return;
    this.lessonService.update(this.selectedLesson.id, this.selectedLesson).subscribe({
      next: () => {
        this.showNotice(`Đã lưu thông tin bài học "${this.selectedLesson?.title}".`);
        this.loadCourseTree(this.selectedCourseId);
      },
      error: err => this.showNotice(err?.error?.message || 'Cập nhật bài học thất bại.', 'err')
    });
  }

  deleteSelectedLesson(): void {
    if (!this.selectedLesson?.id || !confirm(`Xóa bài học "${this.selectedLesson.title}"?`)) return;
    const id = this.selectedLesson.id;
    this.lessonService.delete(id).subscribe({
      next: () => {
        this.selectedLesson = null;
        this.showNotice('Đã xóa bài học.');
        this.loadCourseTree(this.selectedCourseId);
      },
      error: err => this.showNotice(err?.error?.message || 'Xóa bài học thất bại.', 'err')
    });
  }

  // ===============================
  // SECTION (VIDEO + PDF) CRUD
  // ===============================
  uploadSectionPdf(event: Event, section: Section, key: string): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.uploadingKey = key;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: res => {
        section.document_Url = res.url;
        this.uploadingKey = null;
        this.showNotice(`Đã tải lên PDF "${res.fileName}". Nhớ bấm "Lưu Section" để ghi vào DB!`);
        input.value = '';
      },
      error: err => {
        this.uploadingKey = null;
        this.showNotice(err?.error?.message || 'Upload PDF thất bại.', 'err');
        input.value = '';
      }
    });
  }

  saveSection(section: Section): void {
    if (!section.id) return;
    this.sectionService.update(section.id, section).subscribe({
      next: () => {
        this.showNotice(`✓ Đã lưu "${section.title}" (Video/PDF đã cập nhật cho giao diện User).`);
        this.reloadLessonSections(section.lesson_Id);
      },
      error: err => this.showNotice(err?.error?.message || 'Lưu Section thất bại.', 'err')
    });
  }

  addSectionToSelectedLesson(): void {
    if (!this.selectedLesson?.id || !this.newSectionForm.title.trim()) {
      this.showNotice('Nhập tiêu đề Section trước khi thêm.', 'err');
      return;
    }
    const payload: Section = {
      ...this.newSectionForm,
      lesson_Id: this.selectedLesson.id,
      title: this.newSectionForm.title.trim(),
      sort_Order: Number(this.newSectionForm.sort_Order) || (this.selectedSections.length + 1)
    };
    this.sectionService.create(payload).subscribe({
      next: () => {
        this.showNotice(`✓ Đã thêm Section "${payload.title}".`);
        this.reloadLessonSections(this.selectedLesson!.id!);
      },
      error: err => this.showNotice(err?.error?.message || 'Thêm Section thất bại.', 'err')
    });
  }

  deleteSection(section: Section): void {
    if (!section.id || !confirm(`Xóa Section "${section.title}"?`)) return;
    this.sectionService.delete(section.id).subscribe({
      next: () => {
        this.showNotice('Đã xóa Section.');
        this.reloadLessonSections(section.lesson_Id);
      },
      error: err => this.showNotice(err?.error?.message || 'Xóa Section thất bại.', 'err')
    });
  }

  private reloadLessonSections(lessonId: number): void {
    this.sectionService.getByLessonId(lessonId).subscribe({
      next: list => {
        this.sectionsByLesson[lessonId] = [...(list || [])].sort((a, b) => a.sort_Order - b.sort_Order);
        this.newSectionForm = this.emptySection(lessonId, this.sectionsByLesson[lessonId].length + 1);
      }
    });
  }

  // ===============================
  // FLASHCARDS CRUD
  // ===============================
  loadVocabularies(lessonId: number): void {
    this.vocabLoading = true;
    this.lessonService.getVocabularies(lessonId).subscribe({
      next: items => {
        this.vocabularies = [...(items || [])].sort((a, b) => a.sortOrder - b.sortOrder);
        this.vocabForm = this.emptyVocabForm(this.vocabularies.length + 1);
        this.editingVocabId = null;
        this.vocabLoading = false;
      },
      error: () => {
        this.vocabularies = [];
        this.vocabLoading = false;
      }
    });
  }

  uploadVocabAudio(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.uploadingKey = 'vocab_audio';
    this.mediaService.uploadFile(file, 'audio').subscribe({
      next: res => {
        this.vocabForm.audioUrl = res.url;
        this.uploadingKey = null;
        input.value = '';
      },
      error: err => {
        this.uploadingKey = null;
        this.showNotice(err?.error?.message || 'Upload audio thất bại.', 'err');
        input.value = '';
      }
    });
  }

  editVocab(v: LessonVocabulary): void {
    this.editingVocabId = v.id;
    this.vocabForm = {
      word: v.word,
      phonetic: v.phonetic || '',
      partOfSpeech: v.partOfSpeech || '',
      meaningVi: v.meaningVi,
      exampleSentence: v.exampleSentence || '',
      audioUrl: v.audioUrl || '',
      sortOrder: v.sortOrder
    };
  }

  saveVocab(): void {
    if (!this.selectedLesson?.id) return;
    if (!this.vocabForm.word.trim() || !this.vocabForm.meaningVi.trim()) {
      this.showNotice('Nhập Từ vựng và Nghĩa tiếng Việt.', 'err');
      return;
    }
    const lessonId = this.selectedLesson.id;
    const req$ = this.editingVocabId
      ? this.lessonService.updateVocabulary(this.editingVocabId, this.vocabForm)
      : this.lessonService.addVocabulary(lessonId, this.vocabForm);

    req$.subscribe({
      next: () => {
        this.showNotice(this.editingVocabId ? '✓ Đã cập nhật Flashcard.' : '✓ Đã thêm Flashcard mới.');
        this.loadVocabularies(lessonId);
      },
      error: err => this.showNotice(err?.error?.message || 'Lưu từ vựng thất bại.', 'err')
    });
  }

  deleteVocab(id: number): void {
    if (!this.selectedLesson?.id || !confirm('Xóa từ vựng này?')) return;
    this.lessonService.deleteVocabulary(id).subscribe({
      next: () => this.loadVocabularies(this.selectedLesson!.id!),
      error: () => this.showNotice('Xóa từ vựng thất bại.', 'err')
    });
  }

  // ===============================
  // TEST SHORTCUTS (PRE-FILLED)
  // ===============================
  goCreateLevelTest(levelId: number): void {
    this.router.navigate(['/admin/upload-test-level'], {
      queryParams: { courseId: this.selectedCourseId, levelId }
    });
  }

  goCreateLessonTest(levelId: number, lessonId: number): void {
    this.router.navigate(['/admin/upload-test-lesson'], {
      queryParams: { courseId: this.selectedCourseId, levelId, lessonId }
    });
  }

  goEditTest(testId: number): void {
    this.router.navigate(['/admin/testmanager/edittest', testId]);
  }
}
