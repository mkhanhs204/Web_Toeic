import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { MediaService } from '../../core/services/media.service';
import { TestService } from '../../core/services/test.service';
import { TestResultService } from '../../core/services/testresult.service';
import {
  QuestionGroupDto,
  TestDto,
  TestUploadDto,
  ToeicTestViewDto
} from '../../core/models/test.model';
import { TestResultDTO } from '../../core/models/test-result.model';

type OptionKey = string;

interface QuestionOption {
  key: OptionKey;
  text: string;
  answerId?: number;
}

interface Question {
  id: number;
  questionNumber: number;
  questionType?: string;
  partNumber?: number;
  skill?: string;
  groupIndex: number;
  text: string;
  audioUrl?: string;
  imageUrl?: string;
  options: QuestionOption[];
  selectedOption?: OptionKey;
  textAnswer?: string;
  acceptedTexts?: string[];
  flagged?: boolean;
  correctOption?: OptionKey;
  originalId?: number;
}

@Component({
  selector: 'app-test-taking',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './start-test.component.html',
})
export class StartTestComponent implements OnInit, OnDestroy {
  title = '';
  private userId = 0;

  lessonId!: number;
  testId!: number;
  levelId!: number;

  // TOEIC Group Mode state
  isGroupMode = false;
  questionGroups: QuestionGroupDto[] = [];
  activeGroupIndex = 0;
  passScore: number | null = null;
  documentUrl: string | null = null;
  documentEmbedUrl: SafeResourceUrl | null = null;
  showPdfModal = false;

  questions: Question[] = [];
  activeQuestionIndex = 0;

  hours = 0;
  minutes = 0;
  seconds = 0;
  private initialTotalSeconds = 0;
  private totalSeconds = 0;
  private timerId: any;

  showSubmitModal = false;
  scorePercent = 0;
  correctCount = 0;
  totalQuestions = 0;
  listeningScore: number | null = null;
  readingScore: number | null = null;
  totalScore: number | null = null;
  isPassed: boolean | null = null;

  retrying = false;
  submittingResult = false;
  private hasExistingResult = false;
  showIncompleteModal = false;
  showConfirmModal = false;
  showExitWarningModal = false;
  showTimeoutModal = false;
  unansweredCount = 0;
  private autoRetry = false;

  constructor(
    private testService: TestService,
    private testResultService: TestResultService,
    private authService: AuthService,
    private mediaService: MediaService,
    private sanitizer: DomSanitizer,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.userId = this.authService.getCurrentUser()?.id ?? 0;
  }

  ngOnInit(): void {
    this.lessonId = Number(this.route.snapshot.paramMap.get('lessonId')) || 0;
    this.levelId = Number(this.route.snapshot.paramMap.get('levelId')) || 0;
    this.autoRetry = this.route.snapshot.queryParamMap.get('retry') === '1';

    const testParam = this.route.snapshot.paramMap.get('testId')
      ?? this.route.snapshot.paramMap.get('id');

    if (testParam) {
      this.testId = Number(testParam);
      if (this.testId) {
        this.fetchExistingResult();
        this.loadTestHeaderById(this.testId);
        this.loadToeicOrFallback(this.testId);
        return;
      }
    }

    if (this.lessonId > 0) {
      this.loadTestByLesson(this.lessonId);
      return;
    }

    if (this.levelId > 0) {
      this.loadTestByLevel(this.levelId);
      return;
    }

    console.error('No lessonId, levelId, or testId provided.');
  }

  ngOnDestroy(): void {
    this.clearTimer();
  }

  private loadTestByLesson(lessonId: number): void {
    this.testService.getByLesson(lessonId).subscribe({
      next: (tests: TestDto[]) => {
        if (!tests || tests.length === 0) {
          console.error('No test found for this lesson');
          return;
        }

        const test = tests[0];
        this.testId = test.id;
        this.fetchExistingResult();
        this.applyTestHeader(test);
        this.loadToeicOrFallback(test.id);
      },
      error: err => console.error('Error loading tests by lesson', err)
    });
  }

  private loadTestByLevel(levelId: number): void {
    this.testService.getByLevel(levelId).subscribe({
      next: (tests: TestDto[]) => {
        if (!tests || tests.length === 0) {
          console.error('No test found for this level');
          return;
        }

        const test = tests[0];
        this.testId = test.id;
        this.fetchExistingResult();
        this.applyTestHeader(test);
        this.loadToeicOrFallback(test.id);
      },
      error: err => console.error('Error loading tests by level', err)
    });
  }

  private loadTestHeaderById(testId: number): void {
    this.testService.getById(testId).subscribe({
      next: (test: TestDto) => this.applyTestHeader(test),
      error: err => console.error('Error loading test by id', err)
    });
  }

  private applyTestHeader(test: TestDto): void {
    this.title = test.title;
    const totalMinutes = test.timeLimit || 0;
    if (totalMinutes > 0 && this.initialTotalSeconds === 0) {
      this.initialTotalSeconds = totalMinutes * 60;
      this.totalSeconds = this.initialTotalSeconds;
      this.updateHmsFromTotalSeconds();
      this.startTimer();
    }
  }

  private loadToeicOrFallback(testId: number): void {
    this.testService.getToeicTest(testId).subscribe({
      next: (toeic: ToeicTestViewDto) => {
        if (!toeic.questionGroups || toeic.questionGroups.length === 0) {
          this.loadQuestionsFromDetails(testId);
          return;
        }

        this.isGroupMode = true;
        this.title = toeic.title || this.title;
        this.passScore = toeic.passScore ?? null;
        this.documentUrl = toeic.documentUrl || null;
        const embedDoc = this.mediaService.toEmbedUrl(this.documentUrl);
        this.documentEmbedUrl = embedDoc ? this.sanitizer.bypassSecurityTrustResourceUrl(embedDoc) : null;
        this.questionGroups = [...toeic.questionGroups]
          .sort((a, b) => a.sortOrder - b.sortOrder)
          .map(g => ({
            ...g,
            audioUrl: this.mediaService.toDirectMediaUrl(g.audioUrl) || undefined,
            imageUrl: this.mediaService.toDirectMediaUrl(g.imageUrl) || undefined
          }));

        if (toeic.timeLimitMinutes > 0 && this.initialTotalSeconds === 0) {
          this.initialTotalSeconds = toeic.timeLimitMinutes * 60;
          this.totalSeconds = this.initialTotalSeconds;
          this.updateHmsFromTotalSeconds();
          this.startTimer();
        }

        const flattened: Question[] = [];
        let seq = 1;

        this.questionGroups.forEach((group, groupIndex) => {
          const sortedQs = [...(group.questions || [])].sort((a, b) => a.questionNumber - b.questionNumber);
          sortedQs.forEach((q) => {
            let correctOption: OptionKey | undefined;
            const options: QuestionOption[] = (q.answers || []).map((a, idx) => {
              const key = a.optionLabel || ['A', 'B', 'C', 'D'][idx] || String(idx + 1);
              if (a.isCorrect) {
                correctOption = key;
              }
              return {
                key,
                text: a.answerText,
                answerId: a.id
              };
            });

            const acceptedTexts = (q.questionType === 'FillInBlank')
              ? (q.answers || [])
                  .filter(a => a.isCorrect && a.answerText)
                  .flatMap(a => a.answerText.split('|').map(v => this.normalizeBlankText(v)).filter(Boolean))
              : undefined;

            flattened.push({
              id: seq++,
              questionNumber: q.questionNumber || seq - 1,
              questionType: q.questionType || 'SingleChoice',
              partNumber: group.partNumber,
              skill: group.skill,
              groupIndex,
              text: q.questionText || `Question ${q.questionNumber}`,
              audioUrl: this.mediaService.toDirectMediaUrl(q.audioUrl) || undefined,
              imageUrl: this.mediaService.toDirectMediaUrl(q.imageUrl) || undefined,
              options,
              selectedOption: undefined,
              textAnswer: '',
              acceptedTexts,
              flagged: false,
              correctOption,
              originalId: q.id
            });
          });
        });

        this.questions = flattened;
        this.totalQuestions = this.questions.length;
        this.activeQuestionIndex = 0;
        this.activeGroupIndex = 0;

        if (this.autoRetry) {
          this.autoRetry = false;
          this.tryAgain();
        }
      },
      error: () => this.loadQuestionsFromDetails(testId)
    });
  }

  private loadQuestionsFromDetails(testId: number): void {
    this.isGroupMode = false;
    this.testService.getDetails(testId).subscribe({
      next: (dto: TestUploadDto) => {
        this.questions = (dto.questions || []).map((q, index) => {
          const options: QuestionOption[] = [];
          let correctOption: OptionKey | undefined;

          q.answers?.forEach((a, i) => {
            const key = ['A', 'B', 'C', 'D'][i] as OptionKey;
            options.push({
              key,
              text: a.answerText,
              answerId: a.id
            });

            if (a.isCorrect) {
              correctOption = key;
            }
          });

          return {
            id: index + 1,
            questionNumber: index + 1,
            groupIndex: 0,
            text: q.questionText,
            options,
            selectedOption: undefined,
            flagged: false,
            correctOption,
            originalId: q.id
          };
        });

        this.totalQuestions = this.questions.length;
        this.activeQuestionIndex = 0;

        if (this.autoRetry) {
          this.autoRetry = false;
          this.tryAgain();
        }
      },
      error: err => console.error('Error loading test details', err)
    });
  }

  // ====== timer helpers ======
  private startTimer(): void {
    this.clearTimer();
    if (this.totalSeconds <= 0) return;

    this.timerId = setInterval(() => {
      if (this.totalSeconds > 0) {
        this.totalSeconds--;
        this.updateHmsFromTotalSeconds();
      }
      if (this.totalSeconds <= 0) {
        this.clearTimer();
        this.onTimeUp();
      }
    }, 1000);
  }

  private clearTimer(): void {
    if (this.timerId) {
      clearInterval(this.timerId);
      this.timerId = null;
    }
  }

  private updateHmsFromTotalSeconds(): void {
    this.hours = Math.floor(this.totalSeconds / 3600);
    this.minutes = Math.floor((this.totalSeconds % 3600) / 60);
    this.seconds = this.totalSeconds % 60;
  }

  private onTimeUp(): void {
    this.clearTimer();
    this.calculateScore();
    this.unansweredCount = this.questions.length - this.answeredCount;

    if (this.questions.length > 0 && this.answeredCount < this.questions.length) {
      this.showTimeoutModal = true;
      return;
    }
    this.confirmSubmit();
  }

  // ====== getters for UI ======
  get currentQuestion(): Question {
    return this.questions[this.activeQuestionIndex];
  }

  get activeGroup(): QuestionGroupDto | null {
    return this.questionGroups[this.activeGroupIndex] ?? null;
  }

  get activeGroupQuestions(): Question[] {
    return this.questions.filter(q => q.groupIndex === this.activeGroupIndex);
  }

  get answeredCount(): number {
    return this.questions.filter(q => this.isAnswered(q)).length;
  }

  get progressPercent(): number {
    if (this.questions.length === 0) return 0;
    return (this.answeredCount / this.questions.length) * 100;
  }

  // ====== interactions ======
  selectOption(q: Question, optionKey: OptionKey): void {
    q.selectedOption = optionKey;
  }

  toggleFlag(q: Question, checked: boolean): void {
    q.flagged = checked;
  }

  goToGroup(groupIndex: number): void {
    if (groupIndex < 0 || groupIndex >= this.questionGroups.length) return;
    this.activeGroupIndex = groupIndex;
    const firstQIdx = this.questions.findIndex(q => q.groupIndex === groupIndex);
    if (firstQIdx >= 0) {
      this.activeQuestionIndex = firstQIdx;
    }
  }

  goToQuestion(index: number): void {
    if (index < 0 || index >= this.questions.length) return;
    this.activeQuestionIndex = index;
    if (this.isGroupMode) {
      this.activeGroupIndex = this.questions[index].groupIndex;
    }
  }

  prev(): void {
    if (this.isGroupMode) {
      if (this.activeGroupIndex > 0) {
        this.goToGroup(this.activeGroupIndex - 1);
      }
      return;
    }
    if (this.activeQuestionIndex > 0) {
      this.activeQuestionIndex--;
    }
  }

  next(): void {
    if (this.isGroupMode) {
      if (this.activeGroupIndex < this.questionGroups.length - 1) {
        this.goToGroup(this.activeGroupIndex + 1);
      }
      return;
    }
    if (this.activeQuestionIndex < this.questions.length - 1) {
      this.activeQuestionIndex++;
    }
  }

  isPrevDisabled(): boolean {
    return this.isGroupMode ? this.activeGroupIndex === 0 : this.activeQuestionIndex === 0;
  }

  isNextDisabled(): boolean {
    return this.isGroupMode
      ? this.activeGroupIndex >= this.questionGroups.length - 1
      : this.activeQuestionIndex >= this.questions.length - 1;
  }

  isAnswered(q: Question): boolean {
    if (q.questionType === 'FillInBlank') {
      return !!q.textAnswer?.trim();
    }
    return !!q.selectedOption;
  }

  private normalizeBlankText(raw?: string | null): string {
    return (raw || '').trim().replace(/\s+/g, ' ').toLowerCase();
  }

  isCurrent(index: number): boolean {
    if (this.isGroupMode) {
      return this.questions[index]?.groupIndex === this.activeGroupIndex;
    }
    return index === this.activeQuestionIndex;
  }

  private calculateScore(): void {
    let correct = 0;
    for (const q of this.questions) {
      if (q.questionType === 'FillInBlank') {
        const normalized = this.normalizeBlankText(q.textAnswer);
        if (normalized && q.acceptedTexts?.includes(normalized)) {
          correct++;
        }
      } else if (q.correctOption && q.selectedOption === q.correctOption) {
        correct++;
      }
    }
    this.correctCount = correct;
    this.totalQuestions = this.questions.length;
    this.scorePercent = this.totalQuestions > 0
      ? Math.round((correct / this.totalQuestions) * 100)
      : 0;
  }

  onSubmit(): void {
    this.unansweredCount = this.questions.length - this.answeredCount;
    this.showConfirmModal = true;
  }

  confirmSubmit(): void {
    this.showConfirmModal = false;
    this.clearTimer();
    this.calculateScore();

    const testResultDTO: TestResultDTO = {
      userId: this.userId,
      testId: this.testId,
      score: this.scorePercent,
      submittedAt: new Date().toISOString(),
      answers: this.questions.map(q =>
        q.questionType === 'FillInBlank'
          ? {
              questionId: q.originalId ?? q.id,
              answerId: null,
              textAnswer: q.textAnswer?.trim() || null
            }
          : {
              questionId: q.originalId ?? q.id,
              answerId: this.getAnswerId(q),
              textAnswer: null
            }
      )
    };

    this.submittingResult = true;
    this.showSubmitModal = true;

    if (this.hasExistingResult) {
      this.testResultService.updateTestResult(testResultDTO).subscribe({
        next: () => {
          this.testResultService.getByUserAndTest(this.userId, this.testId)
            .pipe(finalize(() => (this.submittingResult = false)))
            .subscribe({
              next: res => this.applyServerGrade(res),
              error: () => (this.submittingResult = false)
            });
        },
        error: (err) => {
          console.error('Error updating test result', err);
          this.submittingResult = false;
        }
      });
    } else {
      this.testResultService.submitTestResult(testResultDTO).subscribe({
        next: (res) => {
          this.hasExistingResult = true;
          if (res?.testResultId) {
            this.testResultService.getById(res.testResultId)
              .pipe(finalize(() => (this.submittingResult = false)))
              .subscribe({
                next: detail => this.applyServerGrade(detail),
                error: () => (this.submittingResult = false)
              });
          } else {
            this.submittingResult = false;
          }
        },
        error: (err) => {
          console.error('Error submitting test result', err);
          this.submittingResult = false;
        }
      });
    }
  }

  private applyServerGrade(res: TestResultDTO): void {
    this.listeningScore = res.listeningScore ?? null;
    this.readingScore = res.readingScore ?? null;
    this.totalScore = res.totalScore ?? null;
    this.isPassed = res.isPassed ?? null;
    if (res.correctCount !== undefined) this.correctCount = res.correctCount;
    if (res.totalQuestions !== undefined) this.totalQuestions = res.totalQuestions;
  }

  cancelSubmit(): void {
    this.showConfirmModal = false;
  }

  getAnswerId(q: Question): number | null {
    if (!q.selectedOption) return null;
    const opt = q.options.find(o => o.key === q.selectedOption);
    return opt?.answerId ?? null;
  }

  closeModal(): void {
    this.showSubmitModal = false;
    this.router.navigate(['/learn/practice']);
  }

  viewDetails(): void {
    if (this.submittingResult) return;
    this.router.navigate(['/users/viewtestdetail', this.testId]);
  }

  tryAgain(): void {
    const payload = this.buildResetPayloadForRetry();
    if (!payload) {
      this.resetClientStateForRetry();
      return;
    }

    this.retrying = true;
    this.testResultService.updateTestResult(payload)
      .pipe(finalize(() => {
        this.resetClientStateForRetry();
        this.retrying = false;
      }))
      .subscribe({
        next: () => {},
        error: err => console.error('Error resetting test result for retry', err)
      });
  }

  goBack(): void {
    if (this.showSubmitModal) {
      if (this.levelId) {
        this.router.navigate(['/users/lessonpage'], { queryParams: { levelId: this.levelId } });
      } else {
        this.router.navigate(['/users/lessonpage']);
      }
      return;
    }

    this.unansweredCount = this.questions.length - this.answeredCount;
    this.showExitWarningModal = true;
  }

  confirmExit(): void {
    this.showExitWarningModal = false;
    if (this.levelId) {
      this.router.navigate(['/users/lessonpage'], { queryParams: { levelId: this.levelId } });
    } else {
      this.router.navigate(['/users/lessonpage']);
    }
  }

  cancelExit(): void {
    this.showExitWarningModal = false;
  }

  proceedAfterTimeout(): void {
    this.showTimeoutModal = false;
    this.confirmSubmit();
  }

  onTimeoutTryAgain(): void {
    this.showTimeoutModal = false;
    this.tryAgain();
  }

  timeoutBackToLesson(): void {
    this.showTimeoutModal = false;
    if (this.levelId) {
      this.router.navigate(['/users/lessonpage'], { queryParams: { levelId: this.levelId } });
    } else {
      this.router.navigate(['/users/lessonpage']);
    }
  }

  private buildResetPayloadForRetry(): TestResultDTO | null {
    if (!this.testId) return null;

    return {
      userId: this.userId,
      testId: this.testId,
      score: 0,
      submittedAt: new Date().toISOString(),
      answers: this.questions.map(q => ({
        questionId: q.originalId ?? q.id,
        answerId: null,
        textAnswer: null
      }))
    };
  }

  private resetClientStateForRetry(): void {
    for (const q of this.questions) {
      q.selectedOption = undefined;
      q.textAnswer = '';
      q.flagged = false;
    }
    this.activeQuestionIndex = 0;
    this.activeGroupIndex = 0;
    this.showSubmitModal = false;
    this.scorePercent = 0;
    this.correctCount = 0;
    this.listeningScore = null;
    this.readingScore = null;
    this.totalScore = null;
    this.isPassed = null;

    if (this.initialTotalSeconds > 0) {
      this.totalSeconds = this.initialTotalSeconds;
      this.updateHmsFromTotalSeconds();
      this.startTimer();
    }
  }

  closeIncompleteModal(): void {
    this.showIncompleteModal = false;
  }

  private fetchExistingResult(): void {
    if (!this.testId || !this.userId) {
      this.hasExistingResult = false;
      return;
    }

    this.testResultService.getByUserAndTest(this.userId, this.testId).subscribe({
      next: () => (this.hasExistingResult = true),
      error: (err) => {
        if (err?.status === 404) {
          this.hasExistingResult = false;
          return;
        }
        console.error('Error checking existing test result', err);
      }
    });
  }
}
