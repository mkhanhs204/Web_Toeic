import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Header } from '../../components/header/header';
import { Footer } from '../../components/footer/footer';
import { Course } from '../../core/models/course.model';
import { Level } from '../../core/models/level.model';
import { Lesson } from '../../core/models/lesson.model';
import { Section } from '../../core/models/section.model';
import { TestDto } from '../../core/models/test.model';
import { CourseService } from '../../core/services/course.service';
import { TestService } from '../../core/services/test.service';
import { ModuleDisplay, StageGroup, groupLevelsIntoStages } from '../../core/utils/stage-grouping.util';

export interface StageLessonEntry {
  lesson: Lesson;
  sections: Section[];
  module: ModuleDisplay<Level>;
}

export interface WeeklyPlanBucket {
  weekNumber: number;
  dayStart: number;
  dayEnd: number;
  items: StageLessonEntry[];
}

@Component({
  standalone: true,
  selector: 'app-stage-detail',
  imports: [CommonModule, FormsModule, RouterModule, Header, Footer],
  templateUrl: './stage-detail.component.html'
})
export class StageDetailComponent implements OnInit {
  courseId = 1;
  stageNumber = 1;

  course: Course | null = null;
  allLevels: Level[] = [];
  allStages: StageGroup<Level>[] = [];
  currentStage: StageGroup<Level> | null = null;

  lessonsByLevel: Map<number, Lesson[]> = new Map();
  sectionsByLesson: Map<number, Section[]> = new Map();
  allTests: TestDto[] = [];

  viewMode: 'modules' | 'weekly' | 'tests' = 'modules';
  selectedModuleId: number | null = null;
  searchQuery = '';
  expandedLessonIds: Set<number> = new Set();
  showGuidePanel = true;

  isLoading = true;
  private requestedModuleId: number | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private courseService: CourseService,
    private testService: TestService
  ) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((q) => {
      const m = Number(q.get('moduleId'));
      this.requestedModuleId = m > 0 ? m : null;
      if (this.currentStage && this.requestedModuleId) {
        const exists = this.currentStage.modules.some((mod) => mod.level.id === this.requestedModuleId);
        if (exists) {
          this.selectedModuleId = this.requestedModuleId;
          this.viewMode = 'modules';
        }
      }
    });

    this.route.paramMap.subscribe((params) => {
      const nextCourseId = Number(params.get('id')) || 1;
      const nextStageNum = Number(params.get('stageNumber')) || 1;
      const needReload = !this.course || nextCourseId !== this.courseId;

      this.courseId = nextCourseId;
      this.stageNumber = nextStageNum;
      this.searchQuery = '';
      this.expandedLessonIds.clear();

      if (needReload) {
        this.loadCourseDetails();
      } else {
        this.syncCurrentStage();
      }
    });
  }

  private loadCourseDetails(): void {
    this.isLoading = true;
    this.lessonsByLevel.clear();
    this.sectionsByLesson.clear();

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
        this.allLevels = rawLevels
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
          const lessons: Lesson[] = (lv.lessons || [])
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

          this.lessonsByLevel.set(lv.id, lessons);

          for (const ls of lv.lessons || []) {
            const sections: Section[] = (ls.sections || [])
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

            this.sectionsByLesson.set(ls.id, sections);
          }
        }

        this.allStages = groupLevelsIntoStages(this.allLevels);
        this.syncCurrentStage();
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

  private syncCurrentStage(): void {
    this.currentStage =
      this.allStages.find((s) => s.stageNumber === this.stageNumber) ?? this.allStages[0] ?? null;

    if (this.currentStage) {
      if (
        this.requestedModuleId &&
        this.currentStage.modules.some((m) => m.level.id === this.requestedModuleId)
      ) {
        this.selectedModuleId = this.requestedModuleId;
      } else {
        this.selectedModuleId = this.currentStage.modules[0]?.level.id ?? null;
      }
    }
  }

  switchStage(stageNum: number): void {
    if (stageNum === this.stageNumber) return;
    this.router.navigate(['/users/viewcourse', this.courseId, 'stage', stageNum]);
  }

  selectModule(levelId?: number): void {
    if (!levelId) return;
    this.selectedModuleId = levelId;
    this.viewMode = 'modules';
  }

  get activeModule(): ModuleDisplay<Level> | null {
    if (!this.currentStage) return null;
    return (
      this.currentStage.modules.find((m) => m.level.id === this.selectedModuleId) ??
      this.currentStage.modules[0] ??
      null
    );
  }

  getModuleLessons(levelId?: number): Lesson[] {
    if (!levelId) return [];
    const list = this.lessonsByLevel.get(levelId) ?? [];
    const q = this.searchQuery.trim().toLowerCase();
    if (!q) return list;

    return list.filter((ls) => {
      const secs = ls.id ? (this.sectionsByLesson.get(ls.id) ?? []) : [];
      return (
        ls.title.toLowerCase().includes(q) ||
        `day ${ls.dayNumber || ''}`.includes(q) ||
        (ls.skill || '').toLowerCase().includes(q) ||
        secs.some((s) => s.title.toLowerCase().includes(q))
      );
    });
  }

  getRawModuleLessonCount(levelId?: number): number {
    return levelId ? (this.lessonsByLevel.get(levelId)?.length ?? 0) : 0;
  }

  getLessonSections(lessonId?: number): Section[] {
    return lessonId ? (this.sectionsByLesson.get(lessonId) ?? []) : [];
  }

  getLessonVideoCount(lessonId?: number): number {
    return this.getLessonSections(lessonId).filter((s) => !!s.video_Url?.trim()).length;
  }

  getLessonPdfCount(lessonId?: number): number {
    return this.getLessonSections(lessonId).filter((s) => !!s.document_Url?.trim()).length;
  }

  getModuleTests(levelId?: number): TestDto[] {
    if (!levelId) return [];
    return this.allTests.filter((t) => t.level_Id === levelId && !t.lesson_Id);
  }

  get stageTests(): { test: TestDto; module: ModuleDisplay<Level> }[] {
    if (!this.currentStage) return [];
    const list: { test: TestDto; module: ModuleDisplay<Level> }[] = [];
    for (const mod of this.currentStage.modules) {
      for (const t of this.getModuleTests(mod.level.id)) {
        list.push({ test: t, module: mod });
      }
    }
    return list;
  }

  get stageTotalLessons(): number {
    if (!this.currentStage) return 0;
    return this.currentStage.modules.reduce((sum, m) => sum + this.getRawModuleLessonCount(m.level.id), 0);
  }

  get stageTotalSections(): number {
    if (!this.currentStage) return 0;
    let total = 0;
    for (const mod of this.currentStage.modules) {
      const lessons = mod.level.id ? (this.lessonsByLevel.get(mod.level.id) ?? []) : [];
      for (const ls of lessons) {
        total += this.getLessonSections(ls.id).length;
      }
    }
    return total;
  }

  get weeklyPlan(): WeeklyPlanBucket[] {
    if (!this.currentStage) return [];
    const q = this.searchQuery.trim().toLowerCase();
    const allEntries: StageLessonEntry[] = [];

    for (const mod of this.currentStage.modules) {
      const lessons = mod.level.id ? (this.lessonsByLevel.get(mod.level.id) ?? []) : [];
      for (const lesson of lessons) {
        const sections = this.getLessonSections(lesson.id);
        if (q) {
          const hit =
            lesson.title.toLowerCase().includes(q) ||
            mod.trackLabel.toLowerCase().includes(q) ||
            `day ${lesson.dayNumber || ''}`.includes(q) ||
            sections.some((s) => s.title.toLowerCase().includes(q));
          if (!hit) continue;
        }
        allEntries.push({ lesson, sections, module: mod });
      }
    }

    allEntries.sort(
      (a, b) =>
        (a.lesson.dayNumber ?? 999) - (b.lesson.dayNumber ?? 999) ||
        (a.module.level.sort_Order ?? 0) - (b.module.level.sort_Order ?? 0) ||
        (a.lesson.sort_Order ?? 0) - (b.lesson.sort_Order ?? 0)
    );

    const bucketMap = new Map<number, WeeklyPlanBucket>();
    for (const entry of allEntries) {
      const day = Math.max(1, entry.lesson.dayNumber || 1);
      const weekNum = Math.ceil(day / 7);
      if (!bucketMap.has(weekNum)) {
        bucketMap.set(weekNum, {
          weekNumber: weekNum,
          dayStart: (weekNum - 1) * 7 + 1,
          dayEnd: weekNum * 7,
          items: []
        });
      }
      bucketMap.get(weekNum)!.items.push(entry);
    }

    return Array.from(bucketMap.values()).sort((a, b) => a.weekNumber - b.weekNumber);
  }

  toggleLessonExpand(lessonId?: number, event?: Event): void {
    event?.stopPropagation();
    if (!lessonId) return;
    if (this.expandedLessonIds.has(lessonId)) {
      this.expandedLessonIds.delete(lessonId);
    } else {
      this.expandedLessonIds.add(lessonId);
    }
  }

  isLessonExpanded(lessonId?: number): boolean {
    return !!lessonId && this.expandedLessonIds.has(lessonId);
  }

  getSkillBadgeClass(skill?: string): string {
    const normalized = (skill || '').toLowerCase();
    if (normalized.includes('listen')) return 'bg-sky-50 text-sky-700 border-sky-200';
    if (normalized.includes('read')) return 'bg-emerald-50 text-emerald-700 border-emerald-200';
    if (normalized.includes('vocab')) return 'bg-indigo-50 text-indigo-700 border-indigo-200';
    if (normalized.includes('grammar')) return 'bg-amber-50 text-amber-700 border-amber-200';
    return 'bg-slate-100 text-slate-600 border-slate-200';
  }

  goLessonPage(levelId?: number, lessonId?: number): void {
    const queryParams: Record<string, number> = {};
    if (levelId) queryParams['levelId'] = levelId;
    if (lessonId) queryParams['lessonId'] = lessonId;
    this.router.navigate(['/users/lessonpage'], { queryParams });
  }

  goStartTest(testId: number): void {
    this.router.navigate(['/users/start-test', testId]);
  }

  goLevelCheckpoint(levelId?: number): void {
    if (!levelId) return;
    this.router.navigate(['/users/start-test/level', levelId]);
  }
}
