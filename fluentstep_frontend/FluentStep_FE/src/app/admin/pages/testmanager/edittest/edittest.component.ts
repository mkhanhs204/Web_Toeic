import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { TestService } from '../../../../core/services/test.service';
import { MediaService } from '../../../../core/services/media.service';
import { API_CONFIG } from '../../../../core/config/api.config';
import {
  QuestionGroupUpsertDto,
  ToeicTestUpsertDto
} from '../../../../core/models/test.model';
import { Level } from '../../../../core/models/level.model';
import { Lesson } from '../../../../core/models/lesson.model';
import { ToeicGroupBuilderComponent } from '../toeic-group-builder/toeic-group-builder.component';

@Component({
  standalone: true,
  selector: 'app-edit-test',
  templateUrl: './edittest.component.html',
  styleUrls: ['./edittest.component.css'],
  imports: [CommonModule, FormsModule, ToeicGroupBuilderComponent],
})
export class EditTestComponent implements OnInit {
  testId!: number;
  saving = false;

  levels: Level[] = [];
  lessons: Lesson[] = [];

  courseId: number | null = 1;
  levelId: number | null = null;
  lessonId: number | null = null;
  title = '';
  description = '';
  documentUrl = '';
  uploadingPdf = false;
  testType = 'LessonPractice';
  timeLimitMinutes = 15;
  passScore: number | null = null;
  isPublished = true;

  questionGroups: QuestionGroupUpsertDto[] = [];

  private baseApi = API_CONFIG.baseUrl;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private testService: TestService,
    private http: HttpClient,
    private mediaService: MediaService
  ) {}

  ngOnInit(): void {
    this.testId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadLevels();
    if (this.testId) {
      this.loadTest();
    }
  }

  private loadTest(): void {
    this.testService.getToeicTest(this.testId).subscribe({
      next: (toeic) => {
        this.courseId = toeic.courseId ?? 1;
        this.levelId = toeic.levelId ?? null;
        this.lessonId = toeic.lessonId ?? null;
        this.title = toeic.title;
        this.description = toeic.description || '';
        this.documentUrl = toeic.documentUrl || '';
        this.testType = toeic.testType || 'LessonPractice';
        this.timeLimitMinutes = toeic.timeLimitMinutes || 15;
        this.passScore = toeic.passScore ?? null;

        this.questionGroups = (toeic.questionGroups || []).map((g, gi) => ({
          partNumber: g.partNumber,
          skill: g.skill,
          title: g.title || `Part ${g.partNumber}`,
          directions: g.directions || '',
          passageContent: g.passageContent || '',
          audioUrl: g.audioUrl || '',
          imageUrl: g.imageUrl || '',
          transcript: g.transcript || '',
          sortOrder: g.sortOrder || gi + 1,
          questions: (g.questions || []).map(q => ({
            questionNumber: q.questionNumber,
            questionType: q.questionType || 'SingleChoice',
            questionText: q.questionText || '',
            audioUrl: q.audioUrl || '',
            imageUrl: q.imageUrl || '',
            explanation: q.explanation || '',
            answers: (q.answers || []).map(a => ({
              optionLabel: a.optionLabel,
              answerText: a.answerText,
              isCorrect: a.isCorrect
            }))
          }))
        }));

        if (this.questionGroups.length === 0) {
          this.questionGroups = [ToeicGroupBuilderComponent.createEmptyGroup(1, 5)];
        }

        if (this.levelId) {
          this.loadLessons(this.levelId);
        }
      },
      error: () => alert('Không thể tải thông tin bài thi.')
    });
  }

  loadLevels(): void {
    const courseId = 1;
    this.http.get<Level[]>(`${this.baseApi}/level/bycourse/${courseId}`).subscribe({
      next: (data) => (this.levels = data),
      error: () => console.error('Cannot load levels')
    });
  }

  loadLessons(levelId: number | null): void {
    if (!levelId) {
      this.lessons = [];
      return;
    }
    this.http.get<Lesson[]>(`${this.baseApi}/lesson/bylevel/${levelId}`).subscribe({
      next: data => (this.lessons = data),
      error: () => console.error('Cannot load lessons')
    });
  }

  uploadPdf(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.uploadingPdf = true;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: res => {
        this.documentUrl = res.url;
        this.uploadingPdf = false;
        input.value = '';
      },
      error: err => {
        this.uploadingPdf = false;
        alert(err?.error?.message || 'Upload PDF thất bại.');
        input.value = '';
      }
    });
  }

  onSave(): void {
    if (!this.title.trim() || !this.timeLimitMinutes) {
      alert('Vui lòng nhập Tên bài test và Thời gian.');
      return;
    }

    this.saving = true;

    const payload: ToeicTestUpsertDto = {
      courseId: this.courseId,
      levelId: this.levelId ? Number(this.levelId) : null,
      lessonId: this.lessonId ? Number(this.lessonId) : null,
      title: this.title.trim(),
      description: this.description,
      documentUrl: this.documentUrl.trim() || undefined,
      examType: 'Toeic',
      testType: this.testType,
      timeLimitMinutes: Number(this.timeLimitMinutes),
      passScore: this.passScore ? Number(this.passScore) : null,
      isPublished: this.isPublished,
      questionGroups: this.questionGroups
    };

    this.testService.updateToeicTest(this.testId, payload).subscribe({
      next: () => {
        this.saving = false;
        alert('Test updated successfully');
        this.router.navigate(['/admin/tests']);
      },
      error: err => {
        this.saving = false;
        console.error('Update failed', err);
        alert(err?.error?.message || 'Failed to update test');
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/tests']);
  }
}
