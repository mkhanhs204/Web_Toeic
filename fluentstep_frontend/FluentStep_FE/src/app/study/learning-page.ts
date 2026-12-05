import { Component, inject } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Course, Program, Skill } from './catalog';
import { StudyStore, TestAttempt, BackendCourseSummary, correctCount, dayKey, wrongQuestionIndexes } from './study-store';
import { groupLevelsIntoStages } from '../core/utils/stage-grouping.util';
import { CourseArt } from './course-art';

@Component({
  imports: [RouterLink, CourseArt],
  templateUrl: './learning-page.html'
})
export class LearningPage {
  readonly store = inject(StudyStore);
  readonly route = inject(ActivatedRoute);
  readonly router = inject(Router);
  readonly score = correctCount;
  readonly groupStages = groupLevelsIntoStages;

  getBackendStages(bc: BackendCourseSummary) {
    return groupLevelsIntoStages(bc.levels || []);
  }

  get primaryBackendCourse(): BackendCourseSummary | undefined {
    return this.store.backendCourses()[0];
  }

  getCourseTotalLessons(bc: BackendCourseSummary): number {
    return (bc.levels || []).reduce((sum, lv) => sum + (lv.lessons?.length || 0), 0);
  }

  get filteredBackendTests() {
    const all = this.store.backendTests();
    const q = this.practiceSearch.trim().toLowerCase();
    const stageFilter = this.practiceStageFilter;

    return all.filter(t => {
      if (stageFilter !== 'ALL') {
        const title = (t.title || '').toLowerCase();
        if (stageFilter === '1' && !title.includes('chặng 1')) return false;
        if (stageFilter === '2' && !title.includes('chặng 2')) return false;
        if (stageFilter === '3' && !title.includes('chặng 3')) return false;
      }
      if (!q) return true;
      return (t.title || '').toLowerCase().includes(q) || (t.description || '').toLowerCase().includes(q);
    });
  }

  getTestStageBadge(title?: string): string {
    const t = (title || '').toLowerCase();
    if (t.includes('chặng 1')) return 'Chặng 1 • 0–300+';
    if (t.includes('chặng 2')) return 'Chặng 2 • 300–600+';
    if (t.includes('chặng 3')) return 'Chặng 3 • 600–800+';
    return 'Luyện thi TOEIC';
  }

  openChapter = '';
  quickAnswer = '';
  quickIndex = 0;
  checked = false;
  kind = '';
  skill = '';
  topic = '';
  practiceStageFilter = 'ALL';
  practiceSearch = '';
  name = this.store.state().profile;
  goal = this.store.state().weeklyGoal ?? 5;
  error = '';

  readonly week = Array.from({ length: 7 }, (_, i) => {
    const d = new Date();
    d.setDate(d.getDate() - ((d.getDay() + 6) % 7) + i);
    return { name: ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN'][i], key: dayKey(d) };
  });

  readonly todayWeekday = ['Chủ Nhật', 'Thứ Hai', 'Thứ Ba', 'Thứ Tư', 'Thứ Năm', 'Thứ Sáu', 'Thứ Bảy'][new Date().getDay()];

  constructor() {
    this.reset();
    this.router.events.pipe(takeUntilDestroyed()).subscribe(e => {
      if (e instanceof NavigationEnd) this.reset();
    });
  }

  get page() { return this.route.snapshot.data['page'] as string; }
  get requested() { return this.route.snapshot.paramMap.get('program') ?? this.store.state().program; }
  get preview() { return this.route.snapshot.queryParamMap.get('preview') === '1'; }
  get trial() { return this.route.snapshot.queryParamMap.get('trial') === '1'; }

  get course() {
    return (this.preview && this.store.state().drafts[this.requested as Program]) || this.store.course(this.requested);
  }

  get lessons() { return this.course?.chapters.flatMap(c => c.lessons) ?? []; }
  get lesson() { return this.lessons.find(l => l.id === this.route.snapshot.paramMap.get('lesson')); }
  get chapter() { return this.course?.chapters.find(ch => ch.lessons.some(l => l.id === this.lesson?.id)); }

  get practiceQuestions() {
    const qs = this.store.test(this.lesson?.practice ?? '')?.questions ?? [];
    const lessonId = this.lesson?.id;
    return [...qs.filter(q => q.lesson === lessonId), ...qs.filter(q => q.lesson !== lessonId)];
  }

  get quick() { return this.practiceQuestions[this.quickIndex]; }

  onQuickAnswer(val: string) {
    this.quickAnswer = val;
    if (this.quick?.correct !== undefined) {
      this.checked = true;
    }
  }

  retryQuick() {
    this.quickAnswer = '';
    this.checked = false;
  }

  nextPractice() {
    this.quickIndex++;
    this.quickAnswer = '';
    this.checked = false;
  }

  get next() { return this.course && this.store.nextLesson(this.course); }

  get nextInfo() {
    return this.course && this.next ? this.store.lessonContext(this.course, this.next.id) : undefined;
  }

  get enrolled() { return this.store.state().enrolled.includes(this.requested as Program); }
  get history() { return this.store.state().attempts.filter(a => a.test.program === this.requested); }

  get latestError() {
    for (const attempt of this.history.filter(a => a.finished)) {
      const wrong = wrongQuestionIndexes(attempt);
      if (wrong.length > 0) {
        const firstIdx = wrong[0];
        return {
          id: attempt.id,
          index: firstIdx,
          count: wrong.length,
          topic: attempt.test.questions[firstIdx].topic,
          testTitle: attempt.test.title
        };
      }
    }
    return undefined;
  }

  get recentWrongTopics(): { topic: string; accuracy: number; wrongCount: number; attemptId: string; firstIndex: number }[] {
    const stats = new Map<string, { total: number; correct: number; wrong: number; attemptId: string; firstIndex: number }>();
    for (const attempt of this.history.filter(a => a.finished)) {
      attempt.test.questions.forEach((q, idx) => {
        if (q.correct === undefined) return;
        const curr = stats.get(q.topic) ?? { total: 0, correct: 0, wrong: 0, attemptId: attempt.id, firstIndex: idx };
        curr.total++;
        if (attempt.answers[q.id] === String(q.correct)) {
          curr.correct++;
        } else {
          if (curr.wrong === 0) {
            curr.attemptId = attempt.id;
            curr.firstIndex = idx;
          }
          curr.wrong++;
        }
        stats.set(q.topic, curr);
      });
    }
    return [...stats.entries()].map(([topic, s]) => ({
      topic,
      accuracy: Math.round((s.correct / s.total) * 100),
      wrongCount: s.wrong,
      attemptId: s.attemptId,
      firstIndex: s.firstIndex
    }));
  }

  get bank() { return this.store.state().bank.filter(t => t.program === this.requested); }

  get topics() {
    return [...new Set(this.bank.flatMap(t => t.questions.filter(q => !this.skill || q.skill === this.skill).map(q => q.topic)))];
  }

  get filteredTests() {
    return this.bank.filter(
      t =>
        (!this.kind || t.type === this.kind) &&
        t.questions.some(q => (!this.skill || q.skill === this.skill) && (!this.topic || q.topic === this.topic))
    );
  }

  attemptsForTest(testId: string): number {
    return this.history.filter(a => a.test.id === testId && a.finished).length;
  }

  chapterTestQuestionCount(testId: string): number {
    return this.store.test(testId)?.questions.length ?? 0;
  }

  get weekCount() { return this.week.filter(d => this.store.state().days.includes(d.key)).length; }

  get returnAttempt() {
    const a = this.store.attempt(this.route.snapshot.queryParamMap.get('from') ?? '');
    return a?.finished ? a : undefined;
  }

  get returnIndex() { return this.route.snapshot.queryParamMap.get('q') ?? '0'; }
  get backCourse() { return this.store.course(this.route.snapshot.queryParamMap.get('course') ?? ''); }
  get completedCount() { return this.lessons.filter(l => this.done(l.id)).length; }

  done(id: string) { return this.store.state().completed.includes(id); }
  count(c: Course) { return c.chapters.reduce((n, ch) => n + ch.lessons.length, 0); }
  chapterCount(ids: { id: string }[]) { return ids.filter(l => this.done(l.id)).length; }

  chapterResult(id: string) {
    const a = this.history.find(a => a.chapter === id && a.finished);
    return a ? this.result(a) : 'Chưa làm';
  }

  result(a: TestAttempt) {
    const count = a.test.questions.filter(q => q.correct !== undefined).length;
    return count ? `${this.score(a)}/${count} câu đúng` : 'Chưa có điểm giám khảo';
  }

  accuracy(skill: Skill) {
    const entries = this.history
      .filter(a => a.finished)
      .flatMap(a =>
        a.test.questions
          .filter(q => q.correct !== undefined && q.skill === skill)
          .map(q => String(q.correct) === a.answers[q.id])
      );
    return entries.length ? `${Math.round((100 * entries.filter(Boolean).length) / entries.length)}%` : 'Chưa có điểm';
  }

  date(value: number) {
    return new Date(value).toLocaleString('vi-VN', { dateStyle: 'short', timeStyle: 'short' });
  }

  startCourse(c: Course) {
    this.store.join(c.id);
    const next = this.store.nextLesson(c);
    void this.router.navigate(next ? ['/learn/lesson', c.id, next.id] : ['/learn/progress']);
  }

  finishLesson() {
    const c = this.course;
    const l = this.lesson;
    if (!c || !l || this.preview) return;
    this.store.complete(c.id, l.id);
    const chapter = this.chapter!;
    const next = chapter.lessons[chapter.lessons.findIndex(item => item.id === l.id) + 1];
    if (next) void this.router.navigate(['/learn/lesson', c.id, next.id]);
    else if (chapter.test) void this.router.navigate(['/exam/intro', chapter.test], { queryParams: { chapter: chapter.id } });
    else void this.router.navigate(['/learn/course', c.id]);
  }

  login() {
    if (!this.name.trim()) {
      this.error = 'Nhập tên hiển thị để tiếp tục.';
      return;
    }
    this.error = '';
    this.store.change(s => {
      s.profile = this.name.trim();
      s.weeklyGoal = this.goal;
      s.signedIn = true;
    });
    void this.router.navigate(this.backCourse ? ['/learn/course', this.backCourse.id] : ['/learn/today']);
  }

  private reset() {
    const c = this.course;
    if (c && this.route.snapshot.paramMap.has('program') && !this.preview) this.store.select(c.id);
    this.openChapter =
      c?.chapters.find(ch => ch.lessons.some(l => l.id === this.next?.id))?.id ??
      c?.chapters[0]?.id ??
      '';
    this.quickIndex = 0;
    this.quickAnswer = '';
    this.checked = false;
    this.topic = '';
    this.skill = '';
    this.kind = '';
    this.name = this.store.state().profile;
    this.goal = this.store.state().weeklyGoal ?? 5;
    if (c && this.lesson && !this.preview && !this.returnAttempt) {
      this.store.visit(c.id, this.lesson.id);
    }
  }
}
