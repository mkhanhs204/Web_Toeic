// src/app/admin/pages/testmanager/upload-test-level/upload-test-level.ts
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { TestUploadDto, QuestionDto } from '../../../../core/models/test.model';
import { Level } from '../../../../core/models/level.model';
import { TestService } from '../../../../core/services/test.service';
import { API_CONFIG } from '../../../../core/config/api.config';


@Component({
  standalone: true,
  selector: 'app-upload-test-level',
  templateUrl: './upload-test-level.html',
  styleUrls: ['./upload-test-level.css'],
  imports: [CommonModule, FormsModule],
})
export class UploadTestLevelComponent implements OnInit {
  // course cố định = 1
  selectedCourseId: number = 1;

  levels: Level[] = [];
  selectedLevelId: number | null = null;

  testName = '';
  duration: number | null = null;
  description = '';
  csvContent = '';

  questions: QuestionDto[] = [];

  uploading = false;

  private baseApi = API_CONFIG.baseUrl;

  constructor(
    private http: HttpClient,
    private router: Router,
    private testService: TestService
  ) {}

  ngOnInit(): void {
    this.loadLevels();
  }

  loadLevels(): void {
    this.http
      .get<Level[]>(`${this.baseApi}/level/bycourse/${this.selectedCourseId}`)
      .subscribe({
        next: (data) => (this.levels = data),
        error: () => console.error('Cannot load levels'),
      });
  }

  onLevelChange(): void {
    // nếu cần xử lý thêm khi chọn level thì viết ở đây
  }

  processCSV(): void {
  const rows = this.csvContent
    .split('\n')
    .map((row) => row.trim())
    .filter(Boolean);

  // Generate unique IDs for each question and map them into QuestionDto format
  this.questions = rows.map<QuestionDto>((row, index) => {
    const cols = row.split(',').map((c) => c.trim());
    const correct = cols[5]?.toUpperCase(); // 'A' | 'B' | 'C' | 'D'

    return {
      id: index + 1, // Generate a unique ID for each question (you can modify this logic if necessary)
      questionText: cols[0],
      answers: [
        { answerText: cols[1], isCorrect: correct === 'A' },
        { answerText: cols[2], isCorrect: correct === 'B' },
        { answerText: cols[3], isCorrect: correct === 'C' },
        { answerText: cols[4], isCorrect: correct === 'D' },
      ],
    };
  });

  console.log('Parsed Questions', this.questions);
}

  onSubmit(): void {
    if (!this.selectedLevelId || !this.testName || !this.duration || !this.csvContent) {
      alert('Please fill all required fields');
      return;
    }

    this.uploading = true;
    this.processCSV();

    const payload: TestUploadDto = {
      level_Id: this.selectedLevelId!,
      lesson_Id: 0,               // final test cho level → không gắn lesson
      title: this.testName,
      timeLimit: this.duration!,
      description: this.description,
      questions: this.questions,
    };

    // gọi API upload final test cho level (theo pattern của lesson)
    this.testService
      .uploadTest(this.selectedCourseId, this.selectedLevelId!,0, payload)
      .subscribe({
        next: () => {
          this.uploading = false;
          alert('Upload successful');
          this.router.navigate(['/admin/tests']);
        },
        error: () => {
          this.uploading = false;
          alert('Upload failed');
        },
      });
  }

  onCancel(): void {
    this.router.navigate(['/admin/tests/addtest']);
  }

  downloadTemplate(): void {
    window.open('/assets/templates/test-template.csv', '_blank');
  }
}
