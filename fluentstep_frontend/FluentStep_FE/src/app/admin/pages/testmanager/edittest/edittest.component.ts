import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { TestService } from '../../../../core/services/test.service';
import { API_CONFIG } from '../../../../core/config/api.config';
import { TestUploadDto, TestDto, QuestionDto, AnswerDto } from '../../../../core/models/test.model';
import { Level } from '../../../../core/models/level.model';
import { Lesson } from '../../../../core/models/lesson.model';

@Component({
  standalone: true,
  selector: 'app-edit-test',
  templateUrl: './edittest.component.html',
  styleUrls: ['./edittest.component.css'],
  imports: [CommonModule, FormsModule],
})
export class EditTestComponent implements OnInit {

  testId!: number;
  saving = false;

  levels: Level[] = [];
  lessons: Lesson[] = [];

  test: TestDto = {
    id: 0,
    level_Id: 0,
    lesson_Id: 0,
    course_Id: 1, // mặc định course = 1
    timeLimit: 0,
    title: '',
    description: '',
    createdAt: '',
    questions: [],
  };

  questions: QuestionForm[] = [];

  private baseApi = API_CONFIG.baseUrl; // đổi theo API của bạn

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private testService: TestService,
    private http: HttpClient
  ) {}

  ngOnInit(): void {
    this.testId = Number(this.route.snapshot.paramMap.get('id'));
    if (this.testId) {
      this.loadTest();
    }
    this.loadLevels();
  }

 private loadTest(): void {
  this.testService.getDetails(this.testId).subscribe(dto => {
    this.test.title = dto.title;
    this.test.description = dto.description;
    this.test.timeLimit = dto.timeLimit;
    this.test.level_Id = dto.level_Id;
    this.test.lesson_Id = dto.lesson_Id!; 

    // map questions
    this.questions = (dto.questions || []).map((q, index) => {
      const options = ['', '', '', ''];
      let correctOption: 'A'|'B'|'C'|'D' = 'A';

      q.answers?.forEach((a, i) => {
        options[i] = a.answerText || '';
        if (a.isCorrect) correctOption = ['A','B','C','D'][i] as 'A'|'B'|'C'|'D';
      });

      return {
        id: index + 1,
        text: q.questionText,
        optionA: options[0],
        optionB: options[1],
        optionC: options[2],
        optionD: options[3],
        correctOption
      };
    });

    if (this.test.level_Id) this.loadLessons(this.test.level_Id);
  });
}



  private getCorrectOption(answers: AnswerDto[]): 'A' | 'B' | 'C' | 'D' {
    const idx = answers.findIndex(a => a.isCorrect);
    return ['A','B','C','D'][idx] as 'A'|'B'|'C'|'D';
  }

  loadLevels(): void {
    const courseId = 1; // mặc định
    this.http.get<Level[]>(`${this.baseApi}/level/bycourse/${courseId}`)
      .subscribe({
        next: (data) => this.levels = data,
        error: () => console.error('Cannot load levels')
      });
  }

  loadLessons(levelId: number): void {
    this.http.get<Lesson[]>(`${this.baseApi}/lesson/bylevel/${levelId}`)
      .subscribe({
        next: data => this.lessons = data,
        error: () => console.error('Cannot load lessons')
      });
  }

  addQuestion(): void {
    this.questions.push({
      id: this.questions.length + 1,
      text: '',
      optionA: '',
      optionB: '',
      optionC: '',
      optionD: '',
      correctOption: 'A'
    });
  }

  removeQuestion(index: number): void {
    if (confirm('Are you sure you want to delete this question?')) {
      this.questions.splice(index, 1);
    }
  }

  onSave(): void {
  if (!this.test.title || !this.test.timeLimit) {
    alert('Please fill title and duration');
    return;
  }

  this.saving = true;

  // Create the payload for the update request
  const payload: TestUploadDto = {
    level_Id: this.test.level_Id,
    lesson_Id: this.test.lesson_Id,
    title: this.test.title,
    timeLimit: this.test.timeLimit,
    description: this.test.description,
    questions: this.questions.map(q => ({
      id: q.id, 
      questionText: q.text,
      answers: [
        { answerText: q.optionA, isCorrect: q.correctOption === 'A' },
        { answerText: q.optionB, isCorrect: q.correctOption === 'B' },
        { answerText: q.optionC, isCorrect: q.correctOption === 'C' },
        { answerText: q.optionD, isCorrect: q.correctOption === 'D' },
      ]
    }))
  };

  this.testService.update(this.testId, payload).subscribe({
    next: () => {
      this.saving = false;
      alert('Test updated successfully');
      this.router.navigate(['/admin/tests']);
    },
    error: err => {
      this.saving = false;
      console.error('Update failed', err);
      alert('Failed to update test');
    }
  });
}


  onCancel(): void {
    this.router.navigate(['/admin/tests']);
  }
}

interface QuestionForm {
  id: number;
  text: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctOption: 'A'|'B'|'C'|'D';
}
