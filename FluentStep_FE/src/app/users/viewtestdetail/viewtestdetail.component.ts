// src/app/users/pages/viewdetails-test/viewdetails-test.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin } from 'rxjs';

import { TestService } from '../../core/services/test.service';
import { TestResultService } from '../../core/services/testresult.service';
import { TestResultDTO } from '../../core/models/test-result.model';
import { AnswerDto, QuestionDto, TestUploadDto } from '../../core/models/test.model';

interface ViewAnswer {
  id: number;
  text: string;
  isCorrect: boolean;
  isSelected: boolean;
}

interface ViewQuestion {
  id: number;
  text: string;
  answers: ViewAnswer[];
  isCorrect: boolean;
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
  private readonly userId = 1;

  questions: ViewQuestion[] = [];

  totalQuestions = 0;
  correctCount = 0;
  scorePercent = 0;

  loading = true;
  loadError: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private testService: TestService,
    private testResultService: TestResultService
  ) {}

  ngOnInit(): void {
    const p = this.route.snapshot.paramMap.get('testId')
      ?? this.route.snapshot.paramMap.get('id');

    this.testId = Number(p);
    if (!this.testId) {
      this.loading = false;
      this.loadError = 'Không đủ dữ liệu để xác minh testId từ route.';
      return;
    }

    this.loadData();
  }

  private loadData(): void {
    this.loading = true;
    this.loadError = null;

    forkJoin({
      detail: this.testService.getDetails(this.testId),
      result: this.testResultService.getByUserAndTest(this.userId, this.testId)
    }).subscribe({
      next: ({ detail, result }) => {
        this.mapData(detail, result);
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
        this.loadError = 'Không đủ dữ liệu để xác minh khi gọi API.';
      }
    });
  }

  private mapData(detail: TestUploadDto, result: TestResultDTO): void {
    if ((detail as any).title) {
      this.title = (detail as any).title;
    }
    this.lessonId = (detail as any).lesson_Id ?? null;

    this.submittedAt = result.submittedAt;

    const answerMap = new Map<number, number | null>();
    for (const a of result.answers || []) {
      answerMap.set(a.questionId, a.answerId);
    }

    const viewQuestions: ViewQuestion[] = [];

    (detail.questions || []).forEach((q: QuestionDto) => {
      const selectedAnswerId = answerMap.get(q.id);

      const viewAnswers: ViewAnswer[] = (q.answers || []).map((ans: AnswerDto) => ({
        id: ans.id!,                   // id đáp án trong test detail
        text: ans.answerText,
        isCorrect: ans.isCorrect,
        isSelected: selectedAnswerId === ans.id
      }));

      const correctOption = viewAnswers.find(a => a.isCorrect);
      const isCorrect =
        !!correctOption && selectedAnswerId === correctOption.id;

      viewQuestions.push({
        id: q.id,
        text: q.questionText,
        answers: viewAnswers,
        isCorrect
      });
    });

    this.questions = viewQuestions;
    this.totalQuestions = viewQuestions.length;
    this.correctCount = viewQuestions.filter(q => q.isCorrect).length;

    this.scorePercent = result.score ?? 0;
    if (!this.scorePercent && this.totalQuestions > 0) {
      this.scorePercent = Math.round((this.correctCount / this.totalQuestions) * 100);
    }
  }

  backToLesson(): void {
    this.router.navigate(['users/lessonpage']);
  }

  retakeTest(): void {
    if (this.lessonId && this.lessonId > 0) {
      this.router.navigate(['/users/start-test/lesson', this.lessonId], {
        queryParams: { retry: 1 }
      });
      return;
    }

    // Fallback: nếu không có lessonId, điều hướng theo testId
    this.router.navigate(['users/start-test', this.testId], {
      queryParams: { retry: 1 }
    });
  }
}
