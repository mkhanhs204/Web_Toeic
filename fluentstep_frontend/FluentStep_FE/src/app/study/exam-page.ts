import { Component, ElementRef, OnDestroy, ViewChild, inject } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { StudyStore, correctCount, wrongQuestionIndexes } from './study-store';
import { ResponseInput } from './response-input';

@Component({
  imports: [RouterLink, ResponseInput],
  templateUrl: './exam-page.html'
})
export class ExamPage implements OnDestroy {
  readonly store = inject(StudyStore);
  readonly route = inject(ActivatedRoute);
  readonly router = inject(Router);
  readonly score = correctCount;

  @ViewChild('passageBox') passageBox?: ElementRef<HTMLElement>;

  now = Date.now();
  confirm = false;
  passage = false;
  onlyWrong = false;
  private readonly passageScroll = new Map<string, number>();
  readonly timer = window.setInterval(() => this.tick(), 1000);

  constructor() {
    this.syncFromRoute();
    this.router.events.pipe(takeUntilDestroyed()).subscribe(e => {
      if (e instanceof NavigationEnd) {
        this.confirm = false;
        this.passage = false;
        this.syncFromRoute();
        this.tick();
      }
    });
  }

  private syncFromRoute() {
    if (this.page === 'review') {
      this.onlyWrong = this.route.snapshot.queryParamMap.get('onlyWrong') === '1';
    } else {
      this.onlyWrong = false;
    }
  }

  get page() { return this.route.snapshot.data['page'] ?? this.route.snapshot.paramMap.get('action'); }
  get a() { return this.store.attempt(this.route.snapshot.paramMap.get('attempt') ?? ''); }
  get test() { return this.page === 'intro' ? this.store.test(this.route.snapshot.paramMap.get('test') ?? '') : this.a?.test; }

  get index() {
    if (this.page !== 'review') return this.a?.current ?? 0;
    const q = Number(this.route.snapshot.queryParamMap.get('q'));
    return this.test?.questions[q] ? q : 0;
  }

  get q() { return this.test?.questions[this.index]; }
  get skills() { return [...new Set(this.test?.questions.map(q => q.skill) ?? [])]; }

  get seconds() {
    return this.a ? Math.max(0, Math.ceil((this.a.started + this.a.test.minutes * 60000 - this.now) / 1000)) : 0;
  }

  get clock() {
    return `${String(Math.floor(this.seconds / 60)).padStart(2, '0')}:${String(this.seconds % 60).padStart(2, '0')}`;
  }

  get blanks() { return this.a?.test.questions.filter(q => !this.a?.answers[q.id]?.trim()).length ?? 0; }
  get objective() { return this.test?.questions.filter(q => q.correct !== undefined).length ?? 0; }
  get duration() { return this.a?.finished ? Math.max(1, Math.ceil((this.a.finished - this.a.started) / 1000)) : 0; }

  get durationLabel() {
    const mins = Math.floor(this.duration / 60);
    const secs = this.duration % 60;
    return mins > 0 ? `${mins} phút ${secs} giây` : `${secs} giây`;
  }

  get topics() { return [...new Set(this.test?.questions.map(q => q.topic) ?? [])]; }

  get wrongIndexes() {
    return this.a ? wrongQuestionIndexes(this.a) : [];
  }

  get currentIsCorrect(): boolean | null {
    if (!this.a || !this.q || this.q.correct === undefined) return null;
    return this.a.answers[this.q.id] === String(this.q.correct);
  }

  get previewBackLink(): string {
    return this.route.snapshot.queryParamMap.get('fromStudio') === 'bank' ? '/studio/bank' : '/studio/curriculum';
  }

  topicResult(topic: string) {
    const a = this.a!;
    const qs = a.test.questions.filter(q => q.topic === topic && q.correct !== undefined);
    return qs.length ? `${qs.filter(q => String(q.correct) === a.answers[q.id]).length}/${qs.length} đúng` : 'Chưa có điểm giám khảo';
  }

  onPassageScroll(event: Event) {
    const id = this.q?.id;
    const el = event.target as HTMLElement | null;
    if (id && el) {
      this.passageScroll.set(id, el.scrollTop);
    }
  }

  setMobileReadingTab(showPassage: boolean) {
    const id = this.q?.id;
    if (this.passage && !showPassage && id && this.passageBox?.nativeElement) {
      this.passageScroll.set(id, this.passageBox.nativeElement.scrollTop);
    }
    this.passage = showPassage;
    if (showPassage && id) {
      const saved = this.passageScroll.get(id) ?? 0;
      window.requestAnimationFrame(() => {
        if (this.passageBox?.nativeElement) {
          this.passageBox.nativeElement.scrollTop = saved;
        }
      });
    }
  }

  start() {
    if (this.test) {
      const id = this.store.start(this.test, this.route.snapshot.queryParamMap.get('chapter') ?? undefined);
      void this.router.navigate(['/exam/take', id]);
    }
  }

  select(i: number) {
    if (!this.a || !this.test?.questions[i]) return;
    this.passage = false;
    if (this.page === 'review') {
      void this.router.navigate([], {
        relativeTo: this.route,
        queryParams: { q: i, onlyWrong: this.onlyWrong ? 1 : null },
        replaceUrl: true
      });
    } else {
      this.store.updateAttempt(this.a.id, a => { a.current = i; });
    }
  }

  toggleOnlyWrong() {
    this.onlyWrong = !this.onlyWrong;
    const targetIndex = this.onlyWrong && this.wrongIndexes.length ? this.wrongIndexes[0] : this.index;
    void this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { q: targetIndex, onlyWrong: this.onlyWrong ? 1 : null },
      replaceUrl: true
    });
  }

  answer(value: string) {
    const id = this.q?.id;
    if (this.a && id) this.store.updateAttempt(this.a.id, a => { a.answers[id] = value; });
  }

  mark() {
    const id = this.q?.id;
    if (this.a && id) {
      this.store.updateAttempt(this.a.id, a => {
        a.marked = a.marked.includes(id) ? a.marked.filter(x => x !== id) : [...a.marked, id];
      });
    }
  }

  finish() {
    if (!this.a) return;
    this.store.finish(this.a.id);
    this.confirm = false;
    void this.router.navigate(['/exam/result', this.a.id], { replaceUrl: true });
  }

  private tick() {
    this.now = Date.now();
    if (!this.a) return;
    if (this.page === 'take') {
      if (this.a.finished) void this.router.navigate(['/exam/result', this.a.id], { replaceUrl: true });
      else if (!this.seconds) this.finish();
    } else if (['review', 'result'].includes(this.page) && !this.a.finished) {
      void this.router.navigate(['/exam/take', this.a.id], { replaceUrl: true });
    }
  }

  ngOnDestroy() { clearInterval(this.timer); }
}
