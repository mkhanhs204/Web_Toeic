import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Level } from '../../../../core/models/level.model';
import { Lesson } from '../../../../core/models/lesson.model';

import { TestUploadDto, QuestionDto, AnswerDto } from '../../../../core/models/test.model';
import { TestService } from '../../../../core/services/test.service';
import { API_CONFIG } from '../../../../core/config/api.config';

@Component({
  standalone: true,
  selector: 'app-upload-test-lesson',
  templateUrl: './upload-test-lesson.html',
  styleUrls: ['./upload-test-lesson.css'],
  imports: [CommonModule, FormsModule]
})
export class UploadTestLessonComponent implements OnInit {
  levels: Level[] = [];
  lessons: Lesson[] = [];

  selectedCourse: number = 1;  // Cố định courseId là 1
  selectedLevel: number | null = null;
  selectedLesson: number | null = null;

  testName = '';
  timeLimit: number | null = null;
  description = '';
  csvContent = '';

  questions: QuestionDto[] = []; // Store parsed questions

  file: File | null = null;
  uploading = false;

  private baseApi = API_CONFIG.baseUrl;

  constructor(private http: HttpClient, private router: Router, private testService: TestService) {}

  ngOnInit(): void {
    this.loadLevels();  // Chỉ load Levels khi đã có selectedCourse = 1
  }

  loadLevels(): void {
    this.http.get<Level[]>(`${this.baseApi}/level/bycourse/${this.selectedCourse}`).subscribe({
      next: (data) => (this.levels = data),
      error: () => console.error('Cannot load levels')
    });
  }

  onCourseChange(): void {
    this.selectedLevel = null;
    this.selectedLesson = null;
    this.lessons = [];
    this.loadLevels();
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

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.file = input.files && input.files[0] ? input.files[0] : null;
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


  upload(): void {
    if (
      !this.selectedCourse ||
      !this.selectedLevel ||
      !this.selectedLesson ||
      !this.testName ||
      !this.timeLimit ||
      !this.csvContent
    ) {
      alert('Please fill all required fields.');
      return;
    }

    this.uploading = true;
    this.processCSV();  // Process the CSV content

    const payload: TestUploadDto = {
      level_Id: this.selectedLevel,
      lesson_Id: this.selectedLesson,
      title: this.testName,
      timeLimit: this.timeLimit,
      description: this.description,
      questions: this.questions, // Send parsed questions
    };

    this.testService.uploadTest(this.selectedCourse, this.selectedLevel, this.selectedLesson, payload).subscribe({
      next: () => {
        this.uploading = false;
        alert('Upload successful');
        this.router.navigate(['/admin/tests']);
      },
      error: () => {
        this.uploading = false;
        alert('Upload failed');
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/tests/addtest']);
  }

  downloadTemplate(): void {
    window.open('/assets/templates/test-template.csv', '_blank');
  }
}
