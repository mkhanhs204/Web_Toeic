import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  QuestionGroupUpsertDto,
  ToeicTestUpsertDto
} from '../../../../core/models/test.model';
import { Level } from '../../../../core/models/level.model';
import { TestService } from '../../../../core/services/test.service';
import { MediaService } from '../../../../core/services/media.service';
import { CourseService } from '../../../../core/services/course.service';
import { Course } from '../../../../core/models/course.model';
import { API_CONFIG } from '../../../../core/config/api.config';
import { ToeicGroupBuilderComponent } from '../toeic-group-builder/toeic-group-builder.component';

@Component({
  standalone: true,
  selector: 'app-upload-test-level',
  templateUrl: './upload-test-level.html',
  styleUrls: ['./upload-test-level.css'],
  imports: [CommonModule, FormsModule, ToeicGroupBuilderComponent],
})
export class UploadTestLevelComponent implements OnInit {
  courses: Course[] = [];
  selectedCourseId: number = 1;
  levels: Level[] = [];
  selectedLevelId: number | null = null;

  testName = '';
  duration: number | null = 45;
  passScore: number | null = 600;
  testType: string = 'LevelCheckpoint';
  description = '';
  documentUrl = '';
  uploadingPdf = false;

  questionGroups: QuestionGroupUpsertDto[] = [
    ToeicGroupBuilderComponent.createEmptyGroup(1, 1),
    ToeicGroupBuilderComponent.createEmptyGroup(2, 5)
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
    if (qCourse > 0) this.selectedCourseId = qCourse;
    if (qLevel > 0) this.selectedLevelId = qLevel;

    this.courseService.getAll().subscribe({
      next: data => {
        this.courses = data || [];
        if (this.courses.length > 0 && !this.courses.some(c => c.id === this.selectedCourseId)) {
          this.selectedCourseId = this.courses[0].id;
        }
        this.loadLevels();
      },
      error: () => this.loadLevels()
    });
  }

  onCourseChange(): void {
    this.selectedLevelId = null;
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
    this.http
      .get<Level[]>(`${this.baseApi}/level/bycourse/${this.selectedCourseId}`)
      .subscribe({
        next: (data) => (this.levels = data),
        error: () => console.error('Cannot load levels'),
      });
  }

  onLevelChange(): void {}

  onSubmit(): void {
    if (!this.selectedLevelId || !this.testName.trim() || !this.duration) {
      alert('Vui lòng chọn Level, nhập Tên bài test và Thời gian.');
      return;
    }

    const totalQuestions = this.questionGroups.reduce((sum, g) => sum + g.questions.length, 0);
    if (totalQuestions === 0) {
      alert('Vui lòng thêm ít nhất 1 câu hỏi.');
      return;
    }

    this.uploading = true;

    const payload: ToeicTestUpsertDto = {
      courseId: this.selectedCourseId,
      levelId: Number(this.selectedLevelId),
      lessonId: null,
      title: this.testName.trim(),
      description: this.description,
      documentUrl: this.documentUrl.trim() || undefined,
      examType: 'Toeic',
      testType: this.testType,
      timeLimitMinutes: Number(this.duration),
      passScore: this.passScore ? Number(this.passScore) : null,
      isPublished: true,
      questionGroups: this.questionGroups
    };

    this.testService.createToeicTest(payload).subscribe({
      next: () => {
        this.uploading = false;
        alert('Upload TOEIC level test successful');
        this.router.navigate(['/admin/tests']);
      },
      error: (err) => {
        this.uploading = false;
        alert(err?.error?.message || 'Upload failed');
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/tests/addtest']);
  }
}
