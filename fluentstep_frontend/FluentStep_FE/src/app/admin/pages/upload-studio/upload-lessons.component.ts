import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Course } from '../../../core/models/course.model';
import { Level } from '../../../core/models/level.model';
import { Lesson } from '../../../core/models/lesson.model';
import { Section } from '../../../core/models/section.model';
import { CourseService } from '../../../core/services/course.service';
import { LessonService } from '../../../core/services/lesson.service';
import { StageGroup, groupLevelsIntoStages } from '../../../core/utils/stage-grouping.util';
import { UploadWorkflowNavComponent } from './upload-workflow-nav.component';

@Component({
  standalone: true,
  selector: 'app-admin-upload-lessons',
  imports: [CommonModule, FormsModule, RouterModule, UploadWorkflowNavComponent],
  templateUrl: './upload-lessons.component.html'
})
export class AdminUploadLessonsComponent implements OnInit {
  courses: Course[] = [];
  selectedCourseId = 0;

  levels: Level[] = [];
  stageGroups: StageGroup<Level>[] = [];
  selectedStageKey = '';
  selectedLevelId = 0;

  lessonsByLevel: Record<number, Lesson[]> = {};
  sectionsByLesson: Record<number, Section[]> = {};

  searchQuery = '';
  editingLessonId: number | null = null;
  form = {
    title: '',
    dayNumber: 1,
    skill: 'Grammar',
    estimatedMinutes: 30,
    sort_Order: 1
  };

  readonly skillOptions = ['Grammar', 'Vocabulary', 'Listening', 'Reading', 'General'];

  loading = false;
  saving = false;
  notice = '';
  noticeType: 'ok' | 'err' = 'ok';

  private initialLevelId = 0;

  constructor(
    private courseService: CourseService,
    private lessonService: LessonService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const qCourse = Number(this.route.snapshot.queryParamMap.get('courseId'));
    this.initialLevelId = Number(this.route.snapshot.queryParamMap.get('levelId')) || 0;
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
    this.resetForm();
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
            this.sectionsByLesson[ls.id] = (ls.sections || []).map((s: any) => ({
              id: s.id,
              lesson_Id: ls.id,
              title: s.title,
              video_Url: s.video_Url || '',
              document_Url: s.document_Url || '',
              theory_Content: s.theory_Content || '',
              sort_Order: s.sort_Order ?? 0,
              duration: s.duration ?? 0
            }));
          }
        }

        this.stageGroups = groupLevelsIntoStages(this.levels);

        // Select initialLevelId if provided, else keep current, else first module
        const targetLevelId =
          this.initialLevelId ||
          (this.levels.some((l) => l.id === this.selectedLevelId) ? this.selectedLevelId : 0) ||
          this.stageGroups[0]?.modules[0]?.level.id ||
          0;
        this.initialLevelId = 0;

        this.selectLevelById(targetLevelId);
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.showNotice('Không tải được chi tiết khóa học.', 'err');
      }
    });
  }

  private selectLevelById(levelId: number): void {
    this.selectedLevelId = levelId;
    const ownerStage = this.stageGroups.find((st) => st.modules.some((m) => m.level.id === levelId));
    this.selectedStageKey = ownerStage?.key || this.stageGroups[0]?.key || '';
    if (!this.editingLessonId) {
      this.prefillDefaultsForSelectedLevel();
    }
  }

  onStageChange(): void {
    const stage = this.stageGroups.find((s) => s.key === this.selectedStageKey);
    const firstLevelId = stage?.modules[0]?.level.id || 0;
    this.selectedLevelId = firstLevelId;
    this.resetForm();
  }

  onLevelChange(): void {
    this.resetForm();
  }

  get currentStageModules() {
    return this.stageGroups.find((s) => s.key === this.selectedStageKey)?.modules || [];
  }

  get currentLevel(): Level | undefined {
    return this.levels.find((l) => l.id === this.selectedLevelId);
  }

  get currentLessons(): Lesson[] {
    const list = this.lessonsByLevel[this.selectedLevelId] || [];
    const q = this.searchQuery.trim().toLowerCase();
    if (!q) return list;
    return list.filter(
      (ls) =>
        ls.title.toLowerCase().includes(q) ||
        `day ${ls.dayNumber || ''}`.includes(q) ||
        (ls.skill || '').toLowerCase().includes(q)
    );
  }

  private prefillDefaultsForSelectedLevel(): void {
    const list = this.lessonsByLevel[this.selectedLevelId] || [];
    const lvTitle = (this.currentLevel?.title || '').toLowerCase();
    let defaultSkill = 'Grammar';
    if (lvTitle.includes('từ vựng') || lvTitle.includes('vocab')) defaultSkill = 'Vocabulary';
    else if (lvTitle.includes('nghe') || lvTitle.includes('listening')) defaultSkill = 'Listening';
    else if (lvTitle.includes('reading') || lvTitle.includes('đọc')) defaultSkill = 'Reading';

    const maxDay = list.reduce((m, l) => Math.max(m, l.dayNumber || 0), 0);
    this.form = {
      title: '',
      dayNumber: maxDay + 1,
      skill: defaultSkill,
      estimatedMinutes: 30,
      sort_Order: list.length + 1
    };
  }

  resetForm(): void {
    this.editingLessonId = null;
    this.prefillDefaultsForSelectedLevel();
  }

  editLesson(ls: Lesson): void {
    this.editingLessonId = ls.id ?? null;
    this.form = {
      title: ls.title,
      dayNumber: ls.dayNumber ?? 1,
      skill: ls.skill || 'Grammar',
      estimatedMinutes: ls.estimatedMinutes ?? 30,
      sort_Order: ls.sort_Order ?? 1
    };
  }

  saveLesson(): void {
    if (!this.selectedLevelId || !this.form.title.trim()) {
      this.showNotice('Vui lòng chọn Level và nhập tên bài học.', 'err');
      return;
    }

    const payload: Lesson = {
      id: this.editingLessonId ?? undefined,
      level_Id: this.selectedLevelId,
      title: this.form.title.trim(),
      dayNumber: Number(this.form.dayNumber) || 1,
      skill: this.form.skill,
      estimatedMinutes: Number(this.form.estimatedMinutes) || 30,
      sort_Order: Number(this.form.sort_Order) || 1
    };

    this.saving = true;
    const req$ = this.editingLessonId
      ? this.lessonService.update(this.editingLessonId, payload)
      : this.lessonService.create(payload);

    req$.subscribe({
      next: () => {
        this.saving = false;
        this.showNotice(
          this.editingLessonId
            ? `Đã cập nhật bài học "${payload.title}".`
            : `Đã thêm bài học mới "${payload.title}".`
        );
        this.editingLessonId = null;
        this.loadCourseDetails(this.selectedCourseId);
      },
      error: (err) => {
        this.saving = false;
        this.showNotice(err?.error?.message || 'Lưu bài học thất bại.', 'err');
      }
    });
  }

  deleteLesson(ls: Lesson): void {
    if (!ls.id) return;
    if (!confirm(`Xóa bài học "${ls.title}"?`)) return;
    this.lessonService.delete(ls.id).subscribe({
      next: () => {
        this.showNotice(`Đã xóa bài học "${ls.title}".`);
        if (this.editingLessonId === ls.id) this.editingLessonId = null;
        this.loadCourseDetails(this.selectedCourseId);
      },
      error: (err) => this.showNotice(err?.error?.message || 'Không thể xóa bài học.', 'err')
    });
  }

  getMediaStats(lessonId?: number): { total: number; videos: number; pdfs: number } {
    const secs = lessonId ? (this.sectionsByLesson[lessonId] || []) : [];
    return {
      total: secs.length,
      videos: secs.filter((s) => !!s.video_Url?.trim()).length,
      pdfs: secs.filter((s) => !!s.document_Url?.trim()).length
    };
  }

  goUploadVideo(lessonId?: number): void {
    if (!lessonId) return;
    this.router.navigate(['/admin/upload/videos'], {
      queryParams: { courseId: this.selectedCourseId, levelId: this.selectedLevelId, lessonId }
    });
  }

  goUploadDocument(lessonId?: number): void {
    if (!lessonId) return;
    this.router.navigate(['/admin/upload/documents'], {
      queryParams: { courseId: this.selectedCourseId, levelId: this.selectedLevelId, lessonId }
    });
  }
}
