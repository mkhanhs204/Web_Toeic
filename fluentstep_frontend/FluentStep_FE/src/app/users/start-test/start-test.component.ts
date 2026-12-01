import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';  // Import Router
import { TestService } from '../../core/services/test.service';
import { TestDto, TestUploadDto } from '../../core/models/test.model';
import { TestResultDTO, AnswerDTO } from '../../core/models/test-result.model';  // Import DTOs
import { TestResultService } from '../../core/services/testresult.service';
import { finalize } from 'rxjs';

type OptionKey = 'A' | 'B' | 'C' | 'D';

interface QuestionOption {
  key: OptionKey;
  text: string;
  answerId?: number;
}

interface Question {
  id: number;
  text: string;
  options: QuestionOption[];
  selectedOption?: OptionKey;
  flagged?: boolean;
  correctOption?: OptionKey;
  originalId?: number; // backend question id
}

@Component({
  selector: 'app-test-taking',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './start-test.component.html',
})
export class StartTestComponent implements OnInit, OnDestroy {
  // header
  title = '';
  private readonly userId = 1;

  // id để load dữ liệu
  lessonId!: number;
  testId!: number;
  levelId!: number;

  // danh sách câu hỏi hiển thị
  questions: Question[] = [];

  // trạng thái màn làm bài
  activeQuestionIndex = 0;

  // timer (có thể set từ test.timeLimit nếu muốn)
  hours = 0;
  minutes = 0;
  seconds = 0;

  // trạng thái nội bộ cho timer
  private initialTotalSeconds = 0;
  private totalSeconds = 0;
  private timerId: any;

  // modal kết quả
  showSubmitModal = false;
  scorePercent = 0;
  correctCount = 0;
  totalQuestions = 0;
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
    private testResultService: TestResultService,  // Inject the TestResultService
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
  // Lấy lessonId nếu có
  this.lessonId = Number(this.route.snapshot.paramMap.get('lessonId')) || 0;

  // Lấy levelId nếu có
  this.levelId = Number(this.route.snapshot.paramMap.get('levelId')) || 0;

  // Kiểm tra query param retry (từ màn view detail retake)
  this.autoRetry = this.route.snapshot.queryParamMap.get('retry') === '1';
    
  // Nếu có testId (test cụ thể)
  const testParam = this.route.snapshot.paramMap.get('testId') 
                 ?? this.route.snapshot.paramMap.get('id');

  if (testParam) {
    this.testId = Number(testParam);
    if (this.testId) {
      this.fetchExistingResult();
      this.loadTestHeaderById(this.testId);
      this.loadQuestionsFromDetails(this.testId);
      return;
    }
  }

  // Trường hợp: Test theo Lesson
  if (this.lessonId > 0) {
    this.loadTestByLesson(this.lessonId);
    return;
  }

  // Trường hợp: Test theo Level
  if (this.levelId > 0) {
    this.loadTestByLevel(this.levelId);
    return;
  }

  console.error("⚠ No lessonId or levelId provided!");
}


  ngOnDestroy(): void {
    this.clearTimer();
  }

  /** Lấy danh sách test theo lesson, chọn test đầu tiên */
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
        this.loadQuestionsFromDetails(test.id);
      },
      error: err => {
        console.error('Error loading tests by lesson', err);
      }
    });
  }

  /** Lấy danh sách test theo level, chọn test đầu tiên */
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
      this.loadQuestionsFromDetails(test.id);
    },
    error: err => {
      console.error('Error loading tests by level', err);
    }
  });
}


  /** Lấy thông tin header test (title, timeLimit) nếu chỉ có testId */
  private loadTestHeaderById(testId: number): void {
    this.testService.getById(testId).subscribe({
      next: (test: TestDto) => {
        this.applyTestHeader(test);
      },
      error: err => {
        console.error('Error loading test by id', err);
      }
    });
  }

  /** Set tiêu đề + timeLimit từ TestDto */
  private applyTestHeader(test: TestDto): void {
    this.title = test.title;

    const totalMinutes = test.timeLimit || 0;
    this.initialTotalSeconds = totalMinutes * 60;
    this.totalSeconds = this.initialTotalSeconds;
    this.updateHmsFromTotalSeconds();
    this.startTimer();
  }

  /** Gọi /api/test/details/{id} để lấy câu hỏi + đáp án */
  private loadQuestionsFromDetails(testId: number): void {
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
            text: q.questionText,
            options,
            selectedOption: undefined,
            flagged: false,
            correctOption
            ,originalId: q.id
          };
        });

        this.totalQuestions = this.questions.length;
        this.activeQuestionIndex = 0;

        // Nếu được yêu cầu retake từ màn detail, reset kết quả và timer
        if (this.autoRetry) {
          this.autoRetry = false;
          this.tryAgain();
        }
      },
      error: err => {
        console.error('Error loading test details', err);
      }
    });
  }

  // ====== timer helpers ======
  private startTimer(): void {
    this.clearTimer();

    if (this.totalSeconds <= 0) {
      return;
    }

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
    const hours = Math.floor(this.totalSeconds / 3600);
    const minutes = Math.floor((this.totalSeconds % 3600) / 60);
    const seconds = this.totalSeconds % 60;

    this.hours = hours;
    this.minutes = minutes;
    this.seconds = seconds;
  }

  private onTimeUp(): void {
    // Hết giờ: chấm điểm và hiển thị thông báo phù hợp
    this.clearTimer();
    this.calculateScore();

    const total = this.questions.length;
    const answered = this.answeredCount;
    this.unansweredCount = total - answered;

    if (total > 0 && answered < total) {
      this.showTimeoutModal = true;
      return;
    }

    // Đã trả lời hết: xử lý như submit bình thường, hiển thị kết quả
    this.confirmSubmit();
  }

  // ====== getter cho UI ======
  get currentQuestion(): Question {
    return this.questions[this.activeQuestionIndex];
  }

  get answeredCount(): number {
    return this.questions.filter(q => !!q.selectedOption).length;
  }

  get progressPercent(): number {
    if (this.questions.length === 0) return 0;
    return (this.answeredCount / this.questions.length) * 100;
  }

  // ====== thao tác khi làm bài ======
  selectOption(q: Question, optionKey: OptionKey): void {
    q.selectedOption = optionKey;
  }

  toggleFlag(q: Question, checked: boolean): void {
    q.flagged = checked;
  }

  goToQuestion(index: number): void {
    if (index < 0 || index >= this.questions.length) return;
    this.activeQuestionIndex = index;
  }

  prev(): void {
    if (this.activeQuestionIndex > 0) {
      this.activeQuestionIndex--;
    }
  }

  next(): void {
    if (this.activeQuestionIndex < this.questions.length - 1) {
      this.activeQuestionIndex++;
    }
  }

  isAnswered(q: Question): boolean {
    return !!q.selectedOption;
  }

  isCurrent(index: number): boolean {
    return index === this.activeQuestionIndex;
  }

  // ====== chấm điểm ======
  private calculateScore(): void {
    let correct = 0;

    for (const q of this.questions) {
      if (q.correctOption && q.selectedOption === q.correctOption) {
        correct++;
      }
    }

    this.correctCount = correct;
    this.totalQuestions = this.questions.length;
    this.scorePercent =
      this.totalQuestions > 0
        ? Math.round((correct / this.totalQuestions) * 100)
        : 0;
  }

  // Method to handle test submission
  onSubmit(): void {
    const total = this.questions.length;
    const answered = this.answeredCount;

    // Nếu chưa trả lời hết tất cả câu hỏi thì chỉ hiện cảnh báo, không nộp bài
    if (total > 0 && answered < total) {
      this.showIncompleteModal = true;
      return;
    }

    // Đã trả lời đầy đủ, hiện modal xác nhận trước khi nộp bài
    this.showConfirmModal = true;
  }

  // Method to confirm and actually submit the test
  confirmSubmit(): void {
    this.showConfirmModal = false;
    this.clearTimer();

    // Calculate the score
    this.calculateScore();

    // Prepare the test result data to be sent to the server
    const testResultDTO: TestResultDTO = {
      userId: this.userId,  // Replace with actual user ID from the session or state
      testId: this.testId,
      score: this.scorePercent,
      submittedAt: new Date().toISOString(),  // Current time in ISO 8601 format
      answers: this.questions.map(q => ({
        questionId: q.originalId ?? q.id,
        answerId: this.getAnswerId(q)  // Get the real answer ID based on selected option
      }))
    };

    const request$ = this.hasExistingResult
      ? this.testResultService.updateTestResult(testResultDTO)
      : this.testResultService.submitTestResult(testResultDTO);

    this.submittingResult = true;

    // Show result modal immediately (optimistic), server submission will follow
    this.showSubmitModal = true;

    // Submit or update the test result on the server
    request$.subscribe({
      next: () => {
        this.hasExistingResult = true;
      },
      error: (err) => {
        console.error('Error submitting test result', err);
      },
      complete: () => {
        this.submittingResult = false;
      }
    });
  }

  // Method to cancel submission
  cancelSubmit(): void {
    this.showConfirmModal = false;
  }

  // Helper method to map the selected option to the answer ID
  getAnswerId(q: Question): number | null {
    if (!q.selectedOption) {
      return null;
    }

    const opt = q.options.find(o => o.key === q.selectedOption);
    return opt?.answerId ?? null;
  }

  closeModal(): void {
    this.showSubmitModal = false;
    // Điều hướng về trang lesson page của users
    this.router.navigate(['users/lessonpage']);
  }

  // Hàm gọi chuyển hướng đến trang xem chi tiết bài kiểm tra
  viewDetails(): void {
    if (this.submittingResult) {
      return;
    }
    // Chuyển hướng đến trang `viewdetails-test` với `testId`
    this.router.navigate(['users/viewtestdetail', this.testId]);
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
        error: (err) => {
          console.error('Error resetting test result for retry', err);
        }
      });
  }

  goBack(): void {
  // Nếu đang ở màn kết quả ➝ quay về đúng lessonpage theo level
  if (this.showSubmitModal) {
    if (this.levelId) {
      this.router.navigate(['/users/lessonpage'], { queryParams: { levelId: this.levelId } });
    } else {
      this.router.navigate(['/users/lessonpage']);
    }
    return;
  }

  // Ngược lại: đang làm bài ➝ bật modal cảnh báo rời trang
  const answered = this.questions.filter(q => !!q.selectedOption).length;
  this.unansweredCount = this.questions.length - answered;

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


  // Method to cancel exit
  cancelExit(): void {
    this.showExitWarningModal = false;
  }

  proceedAfterTimeout(): void {
    this.showTimeoutModal = false;
    this.showSubmitModal = true;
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
    if (!this.testId) {
      return null;
    }

    return {
      userId: this.userId,
      testId: this.testId,
      score: 0,
      submittedAt: new Date().toISOString(),
      answers: this.questions.map(q => ({
        questionId: q.originalId ?? q.id,
        answerId: null
      }))
    };
  }

  private resetClientStateForRetry(): void {
    for (const q of this.questions) {
      q.selectedOption = undefined;
      q.flagged = false;
    }
    this.activeQuestionIndex = 0;
    this.showSubmitModal = false;
    this.scorePercent = 0;
    this.correctCount = 0;

    // reset lại timer về đúng timeLimit ban đầu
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
    if (!this.testId) {
      this.hasExistingResult = false;
      return;
    }

    this.testResultService.getByUserAndTest(this.userId, this.testId).subscribe({
      next: () => {
        this.hasExistingResult = true;
      },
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
