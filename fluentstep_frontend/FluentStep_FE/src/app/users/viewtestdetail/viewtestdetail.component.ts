import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { catchError, forkJoin, of } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { TestService } from '../../core/services/test.service';
import { TestResultService } from '../../core/services/testresult.service';
import { TestResultDTO } from '../../core/models/test-result.model';
import {
  AnswerDto,
  QuestionDto,
  TestUploadDto,
  ToeicTestViewDto
} from '../../core/models/test.model';

interface ViewAnswer {
  id: number;
  label?: string;
  text: string;
  isCorrect: boolean;
  isSelected: boolean;
}

interface ViewQuestion {
  id: number;
  questionNumber: number;
  questionType?: string;
  text: string;
  explanation?: string;
  answers: ViewAnswer[];
  userTextAnswer?: string | null;
  acceptedTextDisplay?: string;
  isCorrect: boolean;
  isBlank: boolean;
}

interface ReviewGroup {
  partNumber: number;
  skill: string;
  title?: string;
  passageContent?: string;
  transcript?: string;
  questions: ViewQuestion[];
}

@Component({
  selector: 'app-viewdetails-test',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './viewtestdetail.component.html',
})
export class ViewdetailsTestComponent implements OnInit {
  testId!: number;
  lessonId: number | null = null;

  title = '';
  submittedAt?: string;
  private userId = 0;

  isGroupMode = false;
  reviewGroups: ReviewGroup[] = [];
  questions: ViewQuestion[] = [];
  reviewFilter: 'all' | 'wrong' | 'blank' = 'all';

  totalQuestions = 0;
  correctCount = 0;
  scorePercent = 0;

  // TOEIC Prep breakdown
  listeningCorrect: number | null = null;
  readingCorrect: number | null = null;
  listeningScore: number | null = null;
  readingScore: number | null = null;
  totalScore: number | null = null;
  isPassed: boolean | null = null;

  loading = true;
  loadError: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService,
    private testService: TestService,
    private testResultService: TestResultService
  ) {
    this.userId = this.authService.getCurrentUser()?.id ?? 0;
  }

  ngOnInit(): void {
    const p = this.route.snapshot.paramMap.get('testId')
      ?? this.route.snapshot.paramMap.get('id');

    this.testId = Number(p);
    if (!this.testId) {
      this.loading = false;
      this.loadError = 'Không xác định được testId từ route.';
      return;
    }

    if (!this.userId) {
      this.loading = false;
      this.loadError = 'Vui lòng đăng nhập lại để xem kết quả bài thi.';
      return;
    }

    this.loadData();
  }

  private loadData(): void {
    this.loading = true;
    this.loadError = null;

    forkJoin({
      toeic: this.testService.getToeicTest(this.testId).pipe(catchError(() => of(null))),
      result: this.testResultService.getByUserAndTest(this.userId, this.testId)
    }).subscribe({
      next: ({ toeic, result }) => {
        if (toeic && toeic.questionGroups && toeic.questionGroups.length > 0) {
          this.mapToeicData(toeic, result);
          this.loading = false;
          return;
        }

        this.testService.getDetails(this.testId).subscribe({
          next: (detail) => {
            this.mapLegacyData(detail, result);
            this.loading = false;
          },
          error: () => {
            this.loading = false;
            this.loadError = 'Không thể tải chi tiết bài kiểm tra.';
          }
        });
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
        this.loadError = 'Chưa tìm thấy kết quả bài thi của bạn.';
      }
    });
  }

  private mapToeicData(toeic: ToeicTestViewDto, result: TestResultDTO): void {
    this.isGroupMode = true;
    this.title = toeic.title;
    this.applyResultSummary(result);

    const answerMap = new Map<number, { answerId: number | null; textAnswer?: string | null }>();
    for (const a of result.answers || []) {
      answerMap.set(a.questionId, { answerId: a.answerId, textAnswer: a.textAnswer });
    }

    const allQuestions: ViewQuestion[] = [];
    const sortedGroups = [...toeic.questionGroups].sort((a, b) => a.sortOrder - b.sortOrder);

    this.reviewGroups = sortedGroups.map((g) => {
      const qs = [...(g.questions || [])]
        .sort((a, b) => a.questionNumber - b.questionNumber)
        .map((q) => {
          const submitted = answerMap.get(q.id);
          const selectedAnswerId = submitted?.answerId ?? null;
          const viewAnswers: ViewAnswer[] = (q.answers || []).map((ans) => ({
            id: ans.id,
            label: ans.optionLabel,
            text: ans.answerText,
            isCorrect: ans.isCorrect,
            isSelected: selectedAnswerId === ans.id
          }));

          const isFillBlank = q.questionType === 'FillInBlank';
          let isCorrect: boolean;
          let isBlank: boolean;
          let userTextAnswer: string | null = null;
          let acceptedTextDisplay: string | undefined;

          if (isFillBlank) {
            userTextAnswer = submitted?.textAnswer?.trim() || null;
            isBlank = !userTextAnswer;
            const acceptedList = (q.answers || [])
              .filter(a => a.isCorrect && a.answerText)
              .flatMap(a => a.answerText.split('|').map(v => v.trim().replace(/\s+/g, ' ').toLowerCase()).filter(Boolean));
            const normalizedInput = (userTextAnswer || '').replace(/\s+/g, ' ').toLowerCase();
            isCorrect = !!normalizedInput && acceptedList.includes(normalizedInput);
            acceptedTextDisplay = (q.answers || [])
              .filter(a => a.isCorrect && a.answerText)
              .map(a => a.answerText)
              .join(' | ');
          } else {
            const correctOpt = viewAnswers.find(a => a.isCorrect);
            isCorrect = !!correctOpt && selectedAnswerId === correctOpt.id;
            isBlank = selectedAnswerId === null || selectedAnswerId === undefined;
          }

          const item: ViewQuestion = {
            id: q.id,
            questionNumber: q.questionNumber,
            questionType: q.questionType,
            text: q.questionText || `Question ${q.questionNumber}`,
            explanation: q.explanation,
            answers: viewAnswers,
            userTextAnswer,
            acceptedTextDisplay,
            isCorrect,
            isBlank
          };
          allQuestions.push(item);
          return item;
        });

      return {
        partNumber: g.partNumber,
        skill: g.skill,
        title: g.title,
        passageContent: g.passageContent,
        transcript: g.transcript,
        questions: qs
      };
    });

    this.questions = allQuestions;
    if (!this.totalQuestions) this.totalQuestions = allQuestions.length;
    if (result.correctCount === undefined) {
      this.correctCount = allQuestions.filter(q => q.isCorrect).length;
    }
  }

  private mapLegacyData(detail: TestUploadDto, result: TestResultDTO): void {
    this.isGroupMode = false;
    if ((detail as any).title) {
      this.title = (detail as any).title;
    }
    this.lessonId = (detail as any).lesson_Id ?? null;
    this.applyResultSummary(result);

    const answerMap = new Map<number, number | null>();
    for (const a of result.answers || []) {
      answerMap.set(a.questionId, a.answerId);
    }

    const viewQuestions: ViewQuestion[] = [];
    (detail.questions || []).forEach((q: QuestionDto, idx: number) => {
      const selectedAnswerId = answerMap.get(q.id) ?? null;
      const viewAnswers: ViewAnswer[] = (q.answers || []).map((ans: AnswerDto) => ({
        id: ans.id!,
        text: ans.answerText,
        isCorrect: ans.isCorrect,
        isSelected: selectedAnswerId === ans.id
      }));

      const correctOption = viewAnswers.find(a => a.isCorrect);
      const isCorrect = !!correctOption && selectedAnswerId === correctOption.id;

      viewQuestions.push({
        id: q.id,
        questionNumber: idx + 1,
        text: q.questionText,
        answers: viewAnswers,
        isCorrect,
        isBlank: selectedAnswerId === null || selectedAnswerId === undefined
      });
    });

    this.questions = viewQuestions;
    this.totalQuestions = viewQuestions.length;
    this.correctCount = viewQuestions.filter(q => q.isCorrect).length;

    if (!this.scorePercent && this.totalQuestions > 0) {
      this.scorePercent = Math.round((this.correctCount / this.totalQuestions) * 100);
    }
  }

  private applyResultSummary(result: TestResultDTO): void {
    this.submittedAt = result.submittedAt;
    this.scorePercent = result.score ?? 0;
    this.totalQuestions = result.totalQuestions ?? 0;
    this.correctCount = result.correctCount ?? 0;
    this.listeningCorrect = result.listeningCorrect ?? null;
    this.readingCorrect = result.readingCorrect ?? null;
    this.listeningScore = result.listeningScore ?? null;
    this.readingScore = result.readingScore ?? null;
    this.totalScore = result.totalScore ?? null;
    this.isPassed = result.isPassed ?? null;
  }

  setFilter(filter: 'all' | 'wrong' | 'blank'): void {
    this.reviewFilter = filter;
  }

  getFilteredQuestions(list: ViewQuestion[]): ViewQuestion[] {
    if (this.reviewFilter === 'wrong') {
      return list.filter(q => !q.isCorrect && !q.isBlank);
    }
    if (this.reviewFilter === 'blank') {
      return list.filter(q => q.isBlank);
    }
    return list;
  }

  get passedDisplay(): boolean {
    if (this.isPassed !== null) return this.isPassed;
    return this.scorePercent >= 50;
  }

  backToLesson(): void {
    this.router.navigate(['/learn/practice']);
  }

  retakeTest(): void {
    if (this.lessonId && this.lessonId > 0) {
      this.router.navigate(['/users/start-test/lesson', this.lessonId], {
        queryParams: { retry: 1 }
      });
      return;
    }

    this.router.navigate(['/users/start-test', this.testId], {
      queryParams: { retry: 1 }
    });
  }
}
