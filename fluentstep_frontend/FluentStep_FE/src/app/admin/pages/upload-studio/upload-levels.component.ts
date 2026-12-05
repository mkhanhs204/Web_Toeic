import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Course } from '../../../core/models/course.model';
import { Level } from '../../../core/models/level.model';
import { CourseService } from '../../../core/services/course.service';
import { LevelService } from '../../../core/services/level.service';
import { StageGroup, groupLevelsIntoStages } from '../../../core/utils/stage-grouping.util';
import { UploadWorkflowNavComponent } from './upload-workflow-nav.component';

@Component({
  standalone: true,
  selector: 'app-admin-upload-levels',
  imports: [CommonModule, FormsModule, RouterModule, UploadWorkflowNavComponent],
  templateUrl: './upload-levels.component.html'
})
export class AdminUploadLevelsComponent implements OnInit {
  courses: Course[] = [];
  selectedCourseId = 0;

  levels: Level[] = [];
  stageGroups: StageGroup<Level>[] = [];
  lessonCountByLevel: Record<number, number> = {};

  editingLevelId: number | null = null;
  form = {
    stageNumber: 1,
    trackName: 'Ngữ pháp',
    title: '',
    description: '',
    targetScore: 300,
    difficulty: 1,
    sort_Order: 1,
    is_Active: true
  };

  readonly stagePresets = [
    { stageNumber: 1, label: 'Chặng 1 • Nền tảng (0 – 300+)', targetScore: 300, difficulty: 1 },
    { stageNumber: 2, label: 'Chặng 2 • Trung cấp (300 – 600+)', targetScore: 600, difficulty: 2 },
    { stageNumber: 3, label: 'Chặng 3 • Chuyên sâu (600 – 800+)', targetScore: 800, difficulty: 3 }
  ];

  loading = false;
  saving = false;
  seeding = false;
  notice = '';
  noticeType: 'ok' | 'err' = 'ok';

  constructor(
    private courseService: CourseService,
    private levelService: LevelService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const qCourse = Number(this.route.snapshot.queryParamMap.get('courseId'));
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
          this.loadLevelsForCourse(this.selectedCourseId);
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
    this.resetForm();
    if (this.selectedCourseId > 0) {
      this.loadLevelsForCourse(this.selectedCourseId);
    }
  }

  loadLevelsForCourse(courseId: number): void {
    this.loading = true;
    this.lessonCountByLevel = {};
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
            targetScore: lv.targetScore ?? lv.target_Score ?? 300,
            sort_Order: lv.sort_Order ?? 0,
            is_Active: true
          }))
          .sort((a, b) => a.sort_Order - b.sort_Order);

        for (const lv of rawLevels) {
          this.lessonCountByLevel[lv.id] = (lv.lessons || []).length;
        }

        this.stageGroups = groupLevelsIntoStages(this.levels);
        if (!this.editingLevelId) {
          this.form.sort_Order = this.levels.length + 1;
        }
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.showNotice('Không tải được danh sách Level của khóa học.', 'err');
      }
    });
  }

  onStagePresetChange(stageNum: number): void {
    const preset = this.stagePresets.find((p) => p.stageNumber === Number(stageNum));
    if (preset) {
      this.form.stageNumber = preset.stageNumber;
      this.form.targetScore = preset.targetScore;
      this.form.difficulty = preset.difficulty;
    }
  }

  applyTitleTemplate(trackLabel: string): void {
    this.form.trackName = trackLabel;
    this.form.title = `Chặng ${this.form.stageNumber} • ${trackLabel} (...)`;
  }

  editLevel(lv: Level): void {
    this.editingLevelId = lv.id ?? null;
    const match = (lv.title || '').match(/^Chặng\s*(\d+)/i);
    const stageNum = match ? Number(match[1]) : (lv.difficulty || 1);
    this.form = {
      stageNumber: stageNum,
      trackName: '',
      title: lv.title,
      description: lv.description || '',
      targetScore: lv.targetScore ?? (stageNum * 300),
      difficulty: lv.difficulty ?? stageNum,
      sort_Order: lv.sort_Order ?? 1,
      is_Active: lv.is_Active ?? true
    };
  }

  resetForm(): void {
    this.editingLevelId = null;
    this.form = {
      stageNumber: 1,
      trackName: 'Ngữ pháp',
      title: '',
      description: '',
      targetScore: 300,
      difficulty: 1,
      sort_Order: this.levels.length + 1,
      is_Active: true
    };
  }

  saveLevel(): void {
    if (!this.selectedCourseId || !this.form.title.trim()) {
      this.showNotice('Vui lòng chọn khóa học và nhập tên Level / Học phần.', 'err');
      return;
    }

    const payload: Level = {
      id: this.editingLevelId ?? undefined,
      course_Id: this.selectedCourseId,
      title: this.form.title.trim(),
      description: this.form.description.trim(),
      targetScore: Number(this.form.targetScore) || 300,
      difficulty: Number(this.form.difficulty) || 1,
      sort_Order: Number(this.form.sort_Order) || 1,
      is_Active: this.form.is_Active
    };

    this.saving = true;
    const req$ = this.editingLevelId
      ? this.levelService.update(this.editingLevelId, payload)
      : this.levelService.create(payload);

    req$.subscribe({
      next: () => {
        this.saving = false;
        this.showNotice(
          this.editingLevelId
            ? `Đã cập nhật Level "${payload.title}".`
            : `Đã thêm Level mới "${payload.title}".`
        );
        this.resetForm();
        this.loadLevelsForCourse(this.selectedCourseId);
      },
      error: (err) => {
        this.saving = false;
        this.showNotice(err?.error?.message || 'Lưu Level thất bại.', 'err');
      }
    });
  }

  deleteLevel(lv: Level): void {
    if (!lv.id) return;
    if (!confirm(`Xóa (soft-delete) Level "${lv.title}"?`)) return;
    this.levelService.delete(lv.id).subscribe({
      next: () => {
        this.showNotice(`Đã xóa Level "${lv.title}".`);
        if (this.editingLevelId === lv.id) this.resetForm();
        this.loadLevelsForCourse(this.selectedCourseId);
      },
      error: (err) => this.showNotice(err?.error?.message || 'Không thể xóa Level này.', 'err')
    });
  }

  seedDriveOutline(): void {
    if (!confirm('Đồng bộ sẵn 3 Chặng × 8 Học phần (91 bài học & 15 đề thi) chuẩn Google Drive? Dữ liệu bạn đã nhập sẽ được giữ nguyên.')) {
      return;
    }
    this.seeding = true;
    this.courseService.seedDriveOutline().subscribe({
      next: (res) => {
        this.seeding = false;
        this.showNotice(res?.message || 'Đã đồng bộ cấu trúc TOEIC PREP!');
        this.loadCourses(res?.courseId || this.selectedCourseId);
      },
      error: (err) => {
        this.seeding = false;
        this.showNotice(err?.error?.message || 'Đồng bộ thất bại.', 'err');
      }
    });
  }

  goToLessons(levelId?: number): void {
    if (!levelId) return;
    this.router.navigate(['/admin/upload/lessons'], {
      queryParams: { courseId: this.selectedCourseId, levelId }
    });
  }
}
