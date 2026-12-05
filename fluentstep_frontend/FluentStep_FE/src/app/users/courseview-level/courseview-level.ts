import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Header } from '../../components/header/header';
import { Footer } from '../../components/footer/footer';
import { Course } from '../../core/models/course.model';
import { Level } from '../../core/models/level.model';
import { TestDto } from '../../core/models/test.model';
import { CourseService } from '../../core/services/course.service';
import { TestService } from '../../core/services/test.service';
import { UserProgressService } from '../../core/services/user-progress.service';
import { AuthService } from '../../core/services/auth.service';
import { StageGroup, groupLevelsIntoStages } from '../../core/utils/stage-grouping.util';

@Component({
  selector: 'app-courseview-level',
  imports: [Header, Footer, CommonModule, RouterModule],
  templateUrl: './courseview-level.html',
  styleUrl: './courseview-level.css',
})
export class CourseviewLevel implements OnInit {
  course: Course | null = null;
  levels: Level[] = [];
  stageGroups: StageGroup<Level>[] = [];
  lessonCountByLevel: Map<number, number> = new Map();
  sectionCountByLevel: Map<number, number> = new Map();
  allTests: TestDto[] = [];

  courseId = 0;
  isLoading = true;
  courseProgressPercent = 0;
  completedSectionsCount = 0;

  readonly studySteps = [
    {
      step: '01',
      icon: 'flag',
      title: 'Chọn đúng chặng xuất phát',
      desc: 'Đánh giá trình độ hiện tại (0–300+, 300–600+ hoặc 600–800+) để vào thẳng chặng phù hợp.'
    },
    {
      step: '02',
      icon: 'layers',
      title: 'Học theo Học phần hoặc Lịch tuần',
      desc: 'Mỗi chặng chia tách rõ Ngữ pháp/Reading, Từ vựng và Listening — học trọn mảng hoặc đan xen theo tuần.'
    },
    {
      step: '03',
      icon: 'play_lesson',
      title: 'Video + PDF + Flashcards',
      desc: 'Xem bài giảng, đối chiếu tài liệu PDF ngay trong phòng học và ôn từ vựng qua thẻ âm thanh.'
    },
    {
      step: '04',
      icon: 'quiz',
      title: 'Chốt kiến thức bằng Mini/Final Test',
      desc: 'Hoàn thành bài kiểm tra từng học phần và cuối chặng để phát hiện câu sai và ôn đúng trọng tâm.'
    }
  ];

  constructor(
    private courseService: CourseService,
    private testService: TestService,
    private userProgressService: UserProgressService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      this.courseId = Number(params.get('id')) || 1;
      this.loadCourseData();
      this.loadCourseProgress();
    });
  }

  private loadCourseData(): void {
    this.isLoading = true;
    this.lessonCountByLevel.clear();
    this.sectionCountByLevel.clear();

    this.courseService.getCourseWithDetails(this.courseId).subscribe({
      next: (detail) => {
        this.course = {
          id: detail.id ?? this.courseId,
          title: detail.title ?? 'Khóa học TOEIC',
          description: detail.description ?? '',
          thumbnail: detail.thumbnail ?? '',
          created_At: detail.created_At ?? new Date()
        };

        const rawLevels: any[] = detail?.levels || [];
        this.levels = rawLevels
          .map((lv) => ({
            id: lv.id,
            course_Id: this.courseId,
            title: lv.title,
            description: lv.description || '',
            difficulty: lv.difficulty ?? 1,
            targetScore: lv.targetScore ?? lv.target_Score,
            sort_Order: lv.sort_Order ?? 0,
            is_Active: true
          }))
          .sort((a, b) => a.sort_Order - b.sort_Order);

        for (const lv of rawLevels) {
          const lessons: any[] = lv.lessons || [];
          this.lessonCountByLevel.set(lv.id, lessons.length);
          const secTotal = lessons.reduce((sum, ls) => sum + ((ls.sections || []).length), 0);
          this.sectionCountByLevel.set(lv.id, secTotal);
        }

        this.stageGroups = groupLevelsIntoStages(this.levels);
        this.isLoading = false;
      },
      error: (err) => {
        console.error(err);
        this.isLoading = false;
      }
    });

    this.testService.getAll().subscribe({
      next: (list) => {
        this.allTests = list || [];
      },
      error: () => {}
    });
  }

  private loadCourseProgress(): void {
    const user = this.authService.getCurrentUser();
    if (!user?.id || this.courseId <= 0) return;

    this.userProgressService.getCourseProgress(user.id, this.courseId).subscribe({
      next: (res: any) => {
        const rawPercent = res?.progressPercent ?? res?.progress_Percent ?? 0;
        this.courseProgressPercent = Math.min(100, Math.max(0, Math.round(rawPercent)));
        const details: any[] = Array.isArray(res?.details) ? res.details : [];
        this.completedSectionsCount = details.filter(
          (d) => d.isCompleted === true || d.is_Completed === true
        ).length;
      },
      error: () => {}
    });
  }

  getModuleLessonCount(levelId?: number): number {
    return levelId ? (this.lessonCountByLevel.get(levelId) ?? 0) : 0;
  }

  getStageLessonsCount(stage: StageGroup<Level>): number {
    return stage.modules.reduce((sum, m) => sum + this.getModuleLessonCount(m.level.id), 0);
  }

  getStageSectionsCount(stage: StageGroup<Level>): number {
    return stage.modules.reduce(
      (sum, m) => sum + (m.level.id ? (this.sectionCountByLevel.get(m.level.id) ?? 0) : 0),
      0
    );
  }

  getStageTestsCount(stage: StageGroup<Level>): number {
    const ids = new Set(stage.modules.map((m) => m.level.id).filter(Boolean));
    return this.allTests.filter((t) => t.level_Id && ids.has(t.level_Id) && !t.lesson_Id).length;
  }

  get totalLessonsCount(): number {
    let total = 0;
    this.lessonCountByLevel.forEach((c) => (total += c));
    return total;
  }

  get totalDurationDays(): number {
    return this.stageGroups.reduce((sum, s) => sum + s.durationDays, 0);
  }

  get totalStageTestsCount(): number {
    return this.stageGroups.reduce((sum, s) => sum + this.getStageTestsCount(s), 0);
  }

  openStageDetail(stageNumber: number, moduleId?: number): void {
    const queryParams: Record<string, number> = {};
    if (moduleId) queryParams['moduleId'] = moduleId;
    this.router.navigate(['/users/viewcourse', this.courseId, 'stage', stageNumber], {
      queryParams
    });
  }

  continueFirstStage(): void {
    const firstStage = this.stageGroups[0]?.stageNumber ?? 1;
    this.openStageDetail(firstStage);
  }

  goLessonPage(levelId?: number): void {
    if (!levelId) return;
    this.router.navigate(['/users/lessonpage'], {
      queryParams: { levelId }
    });
  }
}
