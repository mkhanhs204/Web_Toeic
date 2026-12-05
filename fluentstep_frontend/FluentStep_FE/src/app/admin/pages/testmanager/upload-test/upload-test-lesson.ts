import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Level } from '../../../../core/models/level.model';
import { Lesson } from '../../../../core/models/lesson.model';
import {
  QuestionGroupUpsertDto,
  ToeicTestUpsertDto
} from '../../../../core/models/test.model';
import { TestService } from '../../../../core/services/test.service';
import { MediaService } from '../../../../core/services/media.service';
import { CourseService } from '../../../../core/services/course.service';
import { Course } from '../../../../core/models/course.model';
import { API_CONFIG } from '../../../../core/config/api.config';
import { ToeicGroupBuilderComponent } from '../toeic-group-builder/toeic-group-builder.component';

@Component({
  standalone: true,
  selector: 'app-upload-test-lesson',
  templateUrl: './upload-test-lesson.html',
  styleUrls: ['./upload-test-lesson.css'],
  imports: [CommonModule, FormsModule, ToeicGroupBuilderComponent]
})
export class UploadTestLessonComponent implements OnInit {
  courses: Course[] = [];
  levels: Level[] = [];
  lessons: Lesson[] = [];

  selectedCourse: number = 1;
  selectedLevel: number | null = null;
  selectedLesson: number | null = null;

  testName = '';
  timeLimit: number | null = 15;
  passScore: number | null = null;
  testType: string = 'LessonPractice';
  description = '';
  documentUrl = '';
  uploadingPdf = false;

  questionGroups: QuestionGroupUpsertDto[] = [
    ToeicGroupBuilderComponent.createEmptyGroup(1, 5)
  ];

  uploading = false;
  private baseApi = API_CONFIG.baseUrl;

  constructor(
    private http: HttpClient,
    private router: Router,
    private route: ActivatedRoute,
    private testService: TestService,
    private courseService: CourseService,
    private mediaService: MediaService
  ) {}

  ngOnInit(): void {
    const qCourse = Number(this.route.snapshot.queryParamMap.get('courseId'));
    const qLevel = Number(this.route.snapshot.queryParamMap.get('levelId'));
    const qLesson = Number(this.route.snapshot.queryParamMap.get('lessonId'));
    if (qCourse > 0) this.selectedCourse = qCourse;
    if (qLevel > 0) this.selectedLevel = qLevel;
    if (qLesson > 0) this.selectedLesson = qLesson;

    this.courseService.getAll().subscribe({
      next: data => {
        this.courses = data || [];
        if (this.courses.length > 0 && !this.courses.some(c => c.id === this.selectedCourse)) {
          this.selectedCourse = this.courses[0].id;
        }
        this.loadLevels();
        if (this.selectedLevel) {
          this.onLevelChange();
        }
      },
      error: () => this.loadLevels()
    });
  }

  onCourseChange(): void {
    this.selectedLevel = null;
    this.selectedLesson = null;
    this.lessons = [];
    this.loadLevels();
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

  loadLevels(): void {
    this.http.get<Level[]>(`${this.baseApi}/level/bycourse/${this.selectedCourse}`).subscribe({
      next: (data) => (this.levels = data),
      error: () => console.error('Cannot load levels')
    });
  }

  onLevelChange(): void {
    if (this.selectedLevel) {
      this.http.get<Lesson[]>(`${this.baseApi}/lesson/bylevel/${this.selectedLevel}`).subscribe({
        next: (data) => (this.lessons = data),
        error: () => console.error('Cannot load lessons')
      });
    } else {
      this.lessons = [];
    }
  }

  upload(): void {
    if (!this.selectedCourse || !this.selectedLevel || !this.selectedLesson || !this.testName.trim() || !this.timeLimit) {
      alert('Vui lòng nhập đầy đủ Level, Lesson, Tên bài test và Thời gian.');
      return;
    }

    const totalQuestions = this.questionGroups.reduce((sum, g) => sum + g.questions.length, 0);
    if (totalQuestions === 0) {
      alert('Vui lòng thêm ít nhất 1 câu hỏi.');
      return;
    }

    this.uploading = true;

    const payload: ToeicTestUpsertDto = {
      courseId: this.selectedCourse,
      levelId: Number(this.selectedLevel),
      lessonId: Number(this.selectedLesson),
      title: this.testName.trim(),
      description: this.description,
      documentUrl: this.documentUrl.trim() || undefined,
      examType: 'Toeic',
      testType: this.testType,
      timeLimitMinutes: Number(this.timeLimit),
      passScore: this.passScore ? Number(this.passScore) : null,
      isPublished: true,
      questionGroups: this.questionGroups
    };

    this.testService.createToeicTest(payload).subscribe({
      next: () => {
        this.uploading = false;
        alert('Upload TOEIC lesson test successful');
        this.router.navigate(['/admin/tests']);
      },
      error: (err) => {
        this.uploading = false;
        alert(err?.error?.message || 'Upload failed');
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/tests/addtest']);
  }
}
