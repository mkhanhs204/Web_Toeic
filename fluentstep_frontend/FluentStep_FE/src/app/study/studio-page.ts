import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink, RouterLinkActive } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Course, Program, Question, Skill, TestDefinition } from './catalog';
import { StudyStore } from './study-store';

@Component({
  imports: [FormsModule, RouterLink, RouterLinkActive],
  templateUrl: './studio-page.html'
})
export class StudioPage {
  readonly store = inject(StudyStore);
  readonly route = inject(ActivatedRoute);
  readonly links = [
    { key: 'overview', name: 'Tổng quan' },
    { key: 'curriculum', name: 'Chương trình học' },
    { key: 'bank', name: 'Ngân hàng đề' },
    { key: 'users', name: 'Người dùng' }
  ];

  program: Program = this.route.snapshot.queryParamMap.get('program') === 'ielts' ? 'ielts' : this.store.state().program;
  draft = this.readDraft();
  chapterId: string | undefined = this.draft.chapters[0]?.id;
  lessonId: string | undefined = this.chapter?.lessons[0]?.id;
  editTest?: TestDefinition;
  skillFilter = '';
  topicFilter = '';
  message = '';
  messageType: 'ok' | 'wrong' = 'ok';

  constructor() {
    this.route.queryParamMap.pipe(takeUntilDestroyed()).subscribe(params => {
      const p = params.get('program');
      if ((p === 'toeic' || p === 'ielts') && p !== this.program) {
        this.selectProgram(p);
      }
    });
  }

  get section() { return this.route.snapshot.paramMap.get('section'); }
  get hasDraft() { return !!this.store.state().drafts[this.program]; }
  get chapter() { return this.draft.chapters.find(c => c.id === this.chapterId); }
  get lesson() { return this.chapter?.lessons.find(l => l.id === this.lessonId); }
  get allLessons() {
    return this.draft.chapters.flatMap(ch => ch.lessons);
  }
  get tests() { return this.store.state().bank.filter(t => t.program === this.program); }
  get topics() {
    return [...new Set(this.tests.flatMap(t => t.questions.filter(q => !this.skillFilter || q.skill === this.skillFilter).map(q => q.topic)))];
  }
  get filtered() {
    return this.tests.filter(t =>
      t.questions.some(q => (!this.skillFilter || q.skill === this.skillFilter) && (!this.topicFilter || q.topic === this.topicFilter))
    );
  }

  private readDraft(): Course {
    return structuredClone(this.store.state().drafts[this.program] ?? this.store.course(this.program)!);
  }

  testTitle(id: string): string {
    return this.tests.find(t => t.id === id)?.title ?? 'Chưa gắn đề';
  }

  selectProgram(p: Program) {
    this.program = p;
    this.draft = this.readDraft();
    this.pickChapter(this.draft.chapters[0]?.id);
    this.editTest = undefined;
    this.message = '';
    this.skillFilter = '';
    this.topicFilter = '';
  }

  pickChapter(id?: string) {
    this.chapterId = id;
    this.lessonId = this.chapter?.lessons[0]?.id;
  }

  addChapter() {
    const id = crypto.randomUUID();
    this.draft.chapters.push({ id, title: 'Chặng mới', lessons: [], test: '' });
    this.pickChapter(id);
  }

  removeChapter(index: number) {
    if (this.draft.chapters.length <= 1) return;
    this.draft.chapters.splice(index, 1);
    this.pickChapter(this.draft.chapters[Math.max(0, index - 1)]?.id);
  }

  addLesson() {
    if (!this.chapter) return;
    const id = crypto.randomUUID();
    this.chapter.lessons.push({
      id,
      title: 'Bài học mới',
      goal: '',
      content: '',
      example: '',
      minutes: 10,
      practice: ''
    });
    this.lessonId = id;
  }

  removeLesson(index: number) {
    if (!this.chapter) return;
    this.chapter.lessons.splice(index, 1);
    this.lessonId = this.chapter.lessons[Math.max(0, index - 1)]?.id;
  }

  move<T>(list: T[], index: number, delta: number) {
    const next = index + delta;
    if (next >= 0 && next < list.length) {
      [list[index], list[next]] = [list[next], list[index]];
    }
  }

  save(publish = false) {
    if (
      publish &&
      this.draft.chapters.some(
        ch =>
          !ch.title.trim() ||
          !ch.test ||
          !ch.lessons.length ||
          ch.lessons.some(l => !l.title.trim() || !l.goal.trim() || !l.example.trim() || !l.practice || l.minutes < 1)
      )
    ) {
      this.messageType = 'wrong';
      this.message = 'Điền tên, mục tiêu, ví dụ, thời lượng và bài luyện cho mỗi bài học. Mỗi chặng cần có bài học và đề kiểm tra cuối chặng.';
      return false;
    }
    this.store.change(s => {
      if (publish) {
        s.catalog = s.catalog.map(c => (c.id === this.program ? structuredClone(this.draft) : c));
        delete s.drafts[this.program];
      } else {
        s.drafts[this.program] = structuredClone(this.draft);
      }
    });
    this.messageType = 'ok';
    this.message = publish ? '✓ Đã xuất bản khóa học lên giao diện học viên.' : '✓ Đã lưu bản nháp khóa học.';
    return true;
  }

  usage(id: string) {
    const activeCourse = this.store.state().drafts[this.program] ?? this.store.course(this.program)!;
    const labels = activeCourse.chapters.flatMap(ch => [
      ...(ch.test === id ? [`Kiểm tra · ${ch.title}`] : []),
      ...ch.lessons.filter(l => l.practice === id).map(l => `Bài · ${l.title}`)
    ]);
    return ['Thư viện đề', ...labels].join(' · ');
  }

  newQuestion(): Question {
    return {
      id: crypto.randomUUID(),
      skill: this.draft.skills[0] ?? 'Reading',
      topic: '',
      prompt: '',
      material: '',
      options: ['', '', ''],
      correct: 0,
      lesson: this.allLessons[0]?.id ?? '',
      explanation: ''
    };
  }

  openTest(test?: TestDefinition) {
    this.message = '';
    this.editTest = test
      ? structuredClone(test)
      : {
          id: crypto.randomUUID(),
          program: this.program,
          title: '',
          type: 'Theo dạng bài',
          minutes: 5,
          questions: [this.newQuestion()]
        };
  }

  removeQuestion(index: number) {
    if (!this.editTest || this.editTest.questions.length <= 1) return;
    this.editTest.questions.splice(index, 1);
  }

  changeSkill(q: Question, skill: Skill) {
    q.skill = skill;
    if (skill === 'Speaking' || skill === 'Writing') {
      q.options = [];
      delete q.correct;
    } else if (!q.options.length) {
      q.options = ['', '', ''];
      q.correct = 0;
    }
  }

  saveTest() {
    const t = this.editTest;
    if (!t) return;
    if (
      !t.title.trim() ||
      !t.minutes ||
      t.minutes < 1 ||
      !t.questions.length ||
      t.questions.some(
        q => !q.topic.trim() || !q.prompt.trim() || !q.material.trim() || !q.explanation.trim() || q.options.some(o => !o.trim())
      )
    ) {
      this.messageType = 'wrong';
      this.message = 'Điền đủ tên đề, thời gian, dạng bài, câu hỏi, ngữ liệu, lời giải và các phương án.';
      return;
    }
    this.store.change(s => {
      s.bank = [...s.bank.filter(x => x.id !== t.id), structuredClone(t)];
    });
    this.editTest = undefined;
    this.messageType = 'ok';
    this.message = '✓ Đã lưu đề vào ngân hàng đề dùng chung.';
  }
}
