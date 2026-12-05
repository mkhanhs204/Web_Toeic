import { TestBed } from '@angular/core/testing';
import { StudyStore, correctCount, wrongQuestionIndexes } from './study-store';

describe('StudyStore', () => {
  let store: StudyStore;

  beforeEach(() => {
    localStorage.removeItem('fluentstep.study.v1');
    TestBed.configureTestingModule({});
    store = TestBed.inject(StudyStore);
  });

  afterEach(() => {
    localStorage.removeItem('fluentstep.study.v1');
  });

  it('tracks enrollment, lesson completion, and next lesson context', () => {
    const toeic = store.course('toeic')!;
    store.join('toeic');

    const first = store.nextLesson(toeic)!;
    expect(first.id).toBe('where');
    expect(store.lessonContext(toeic, first.id)?.index).toBe(1);

    store.complete('toeic', first.id);
    const second = store.nextLesson(toeic)!;
    expect(second.id).toBe('when');
    expect(store.lessonContext(toeic, second.id)?.index).toBe(2);
    expect(store.state().days.length).toBeGreaterThanOrEqual(1);
  });

  it('creates independent attempts for the same TestDefinition and computes wrong indexes', () => {
    const testDef = store.test('t-part2')!;
    const attempt1Id = store.start(testDef, 'responses');
    store.updateAttempt(attempt1Id, a => {
      a.answers[testDef.questions[0].id] = '0'; // wrong (correct is 1)
      a.answers[testDef.questions[1].id] = String(testDef.questions[1].correct); // right
    });
    store.finish(attempt1Id);

    const attempt2Id = store.start(testDef, 'responses');
    store.updateAttempt(attempt2Id, a => {
      for (const q of testDef.questions) {
        a.answers[q.id] = String(q.correct);
      }
    });
    store.finish(attempt2Id);

    const a1 = store.attempt(attempt1Id)!;
    const a2 = store.attempt(attempt2Id)!;

    expect(store.state().attempts.length).toBe(2);
    expect(correctCount(a1)).toBe(1);
    expect(wrongQuestionIndexes(a1)).toContain(0);
    expect(correctCount(a2)).toBe(testDef.questions.length);
    expect(wrongQuestionIndexes(a2).length).toBe(0);
  });

  it('persists study state to localStorage across reloads', () => {
    store.join('ielts');
    store.complete('ielts', 'details');

    const persisted = JSON.parse(localStorage.getItem('fluentstep.study.v1') || '{}');
    expect(persisted.enrolled).toContain('ielts');
    expect(persisted.completed).toContain('details');
  });
});
