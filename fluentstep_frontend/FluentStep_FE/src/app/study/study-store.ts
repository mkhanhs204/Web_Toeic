import { Injectable, inject, signal } from '@angular/core';
import { Chapter, Course, Program, TestDefinition, courses, tests } from './catalog';
import { CourseService } from '../core/services/course.service';
import { TestService } from '../core/services/test.service';
import { TestDto } from '../core/models/test.model';

export interface BackendSectionSummary {
  id: number;
  title: string;
  video_Url: string;
  document_Url?: string;
  theory_Content: string;
  sort_Order: number;
  duration: number;
}

export interface BackendLessonSummary {
  id: number;
  title: string;
  dayNumber?: number;
  skill?: string;
  estimatedMinutes?: number;
  sort_Order: number;
  sections: BackendSectionSummary[];
}

export interface BackendLevelSummary {
  id: number;
  title: string;
  description: string;
  difficulty: number;
  targetScore?: number;
  sort_Order: number;
  lessons: BackendLessonSummary[];
}

export interface BackendCourseSummary {
  id: number;
  title: string;
  description: string;
  thumbnail: string;
  levels: BackendLevelSummary[];
}

export interface TestAttempt {
  id: string;
  test: TestDefinition;
  started: number;
  finished?: number;
  answers: Record<string, string>;
  marked: string[];
  current: number;
  chapter?: string;
}

export interface StudyState {
  version: 1;
  program: Program;
  profile: string;
  signedIn: boolean;
  weeklyGoal?: number;
  enrolled: Program[];
  completed: string[];
  last: Partial<Record<Program, string>>;
  attempts: TestAttempt[];
  catalog: Course[];
  drafts: Partial<Record<Program, Course>>;
  bank: TestDefinition[];
  days: string[];
}

function initial(): StudyState {
  return {
    version: 1,
    program: 'toeic',
    profile: '',
    signedIn: false,
    enrolled: [],
    completed: [],
    last: {},
    attempts: [],
    catalog: structuredClone(courses),
    drafts: {},
    bank: structuredClone(tests),
    days: []
  };
}

function readState(): StudyState {
  try {
    const value = JSON.parse(localStorage.getItem('fluentstep.study.v1') || 'null');
    if (value?.version === 1 && Array.isArray(value.catalog) && Array.isArray(value.bank)) {
      return value;
    }
  } catch {
    /* Demo can also run when browser storage is disabled. */
  }
  return initial();
}

export function correctCount(a: TestAttempt) {
  return a.test.questions.filter(q => q.correct !== undefined && a.answers[q.id] === String(q.correct)).length;
}

export function wrongQuestionIndexes(a: TestAttempt): number[] {
  return a.test.questions.flatMap((q, i) =>
    q.correct !== undefined && a.answers[q.id] !== String(q.correct) ? [i] : []
  );
}

export function dayKey(date: Date) {
  return [
    date.getFullYear(),
    String(date.getMonth() + 1).padStart(2, '0'),
    String(date.getDate()).padStart(2, '0')
  ].join('-');
}

@Injectable({ providedIn: 'root' })
export class StudyStore {
  private readonly courseApi = inject(CourseService, { optional: true });
  private readonly testApi = inject(TestService, { optional: true });

  readonly state = signal<StudyState>(readState());
  readonly storageWarning = signal('');
  readonly backendCourses = signal<BackendCourseSummary[]>([]);
  readonly backendTests = signal<TestDto[]>([]);
  readonly backendConnected = signal(false);
  readonly syncingBackend = signal(false);

  constructor() {
    this.syncFromBackend();
  }

  syncFromBackend() {
    if (!this.courseApi) return;
    this.syncingBackend.set(true);
    this.courseApi.getAll().subscribe({
      next: list => {
        this.backendConnected.set(true);
        const coursesList = list || [];
        if (coursesList.length === 0) {
          this.backendCourses.set([]);
          this.syncingBackend.set(false);
        } else {
          const collected: BackendCourseSummary[] = [];
          let remaining = coursesList.length;
          for (const item of coursesList) {
            this.courseApi!.getCourseWithDetails(item.id).subscribe({
              next: detail => {
                collected.push({
                  id: detail.id ?? item.id,
                  title: detail.title ?? item.title,
                  description: detail.description ?? item.description ?? '',
                  thumbnail: detail.thumbnail ?? item.thumbnail ?? '',
                  levels: (detail.levels || []).map((lv: any) => ({
                    id: lv.id,
                    title: lv.title,
                    description: lv.description || '',
                    difficulty: lv.difficulty ?? 1,
                    targetScore: lv.targetScore ?? lv.target_Score,
                    sort_Order: lv.sort_Order ?? 0,
                    lessons: (lv.lessons || []).map((ls: any) => ({
                      id: ls.id,
                      title: ls.title,
                      dayNumber: ls.dayNumber,
                      skill: ls.skill,
                      estimatedMinutes: ls.estimatedMinutes,
                      sort_Order: ls.sort_Order ?? 0,
                      sections: ls.sections || []
                    }))
                  }))
                });
              },
              error: () => {
                collected.push({
                  id: item.id,
                  title: item.title,
                  description: item.description || '',
                  thumbnail: item.thumbnail || '',
                  levels: []
                });
              },
              complete: () => {
                remaining--;
                if (remaining === 0) {
                  collected.sort((a, b) => a.id - b.id);
                  this.backendCourses.set(collected);
                  this.syncingBackend.set(false);
                }
              }
            });
          }
        }
      },
      error: () => {
        this.backendConnected.set(false);
        this.syncingBackend.set(false);
      }
    });

    this.testApi?.getAll().subscribe({
      next: list => this.backendTests.set(list || []),
      error: () => {}
    });
  }

  change(fn: (s: StudyState) => void) {
    const next = structuredClone(this.state());
    fn(next);
    try {
      localStorage.setItem('fluentstep.study.v1', JSON.stringify(next));
      this.storageWarning.set('');
    } catch {
      this.storageWarning.set('Bộ nhớ trình duyệt đang đầy hoặc bị chặn. Tiến độ chỉ được giữ trong phiên này.');
    }
    this.state.set(next);
  }

  course(id: string) {
    return this.state().catalog.find(c => c.id === id);
  }

  test(id: string) {
    return this.state().bank.find(t => t.id === id);
  }

  attempt(id: string) {
    return this.state().attempts.find(a => a.id === id);
  }

  select(id: Program) {
    if (id !== this.state().program) {
      this.change(s => { s.program = id; });
    }
  }

  join(id: Program) {
    this.change(s => {
      s.program = id;
      if (!s.enrolled.includes(id)) s.enrolled.push(id);
    });
  }

  nextLesson(c: Course) {
    const lessons = c.chapters.flatMap(ch => ch.lessons);
    return (
      lessons.find(l => l.id === this.state().last[c.id] && !this.state().completed.includes(l.id)) ??
      lessons.find(l => !this.state().completed.includes(l.id))
    );
  }

  lessonContext(c: Course, lessonId: string): { chapter: Chapter; index: number; total: number } | undefined {
    for (const chapter of c.chapters) {
      const idx = chapter.lessons.findIndex(l => l.id === lessonId);
      if (idx >= 0) {
        return { chapter, index: idx + 1, total: chapter.lessons.length };
      }
    }
    return undefined;
  }

  visit(id: Program, lesson: string) {
    if (this.state().last[id] !== lesson && this.state().enrolled.includes(id)) {
      this.change(s => { s.last[id] = lesson; });
    }
  }

  complete(id: Program, lesson: string) {
    this.change(s => {
      if (!s.enrolled.includes(id)) s.enrolled.push(id);
      if (!s.completed.includes(lesson)) s.completed.push(lesson);
      this.activity(s);
    });
  }

  private activity(s: StudyState) {
    const today = dayKey(new Date());
    if (!s.days.includes(today)) s.days.push(today);
  }

  start(test: TestDefinition, chapter?: string) {
    const id = crypto.randomUUID();
    this.change(s => {
      s.program = test.program;
      s.attempts.unshift({
        id,
        test: structuredClone(test),
        started: Date.now(),
        answers: {},
        marked: [],
        current: 0,
        chapter
      });
    });
    return id;
  }

  updateAttempt(id: string, fn: (a: TestAttempt) => void) {
    this.change(s => {
      const a = s.attempts.find(x => x.id === id);
      if (a && !a.finished) fn(a);
    });
  }

  finish(id: string) {
    this.change(s => {
      const a = s.attempts.find(x => x.id === id);
      if (a && !a.finished) {
        a.finished = Math.min(Date.now(), a.started + a.test.minutes * 60000);
        this.activity(s);
      }
    });
  }
}
