import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  QuestionGroupUpsertDto,
  ToeicQuestionUpsertDto
} from '../../../../core/models/test.model';
import { MediaService } from '../../../../core/services/media.service';

@Component({
  standalone: true,
  selector: 'app-toeic-group-builder',
  imports: [CommonModule, FormsModule],
  templateUrl: './toeic-group-builder.component.html'
})
export class ToeicGroupBuilderComponent {
  @Input() groups: QuestionGroupUpsertDto[] = [];
  @Output() groupsChange = new EventEmitter<QuestionGroupUpsertDto[]>();

  readonly partOptions = [
    { part: 1, label: 'Part 1 - Photographs (Listening)' },
    { part: 2, label: 'Part 2 - Question-Response (Listening)' },
    { part: 3, label: 'Part 3 - Conversations (Listening)' },
    { part: 4, label: 'Part 4 - Talks (Listening)' },
    { part: 5, label: 'Part 5 - Incomplete Sentences (Reading)' },
    { part: 6, label: 'Part 6 - Text Completion (Reading)' },
    { part: 7, label: 'Part 7 - Reading Comprehension (Reading)' }
  ];

  csvDrafts: Record<number, string> = {};
  uploadingKey: string | null = null;

  constructor(private mediaService: MediaService) {}

  uploadGroupMedia(event: Event, group: QuestionGroupUpsertDto, field: 'audioUrl' | 'imageUrl', groupIdx: number): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    const key = `${groupIdx}_${field}`;
    this.uploadingKey = key;
    const category = field === 'audioUrl' ? 'audio' : 'images';
    this.mediaService.uploadFile(file, category).subscribe({
      next: res => {
        group[field] = res.url;
        this.uploadingKey = null;
        this.emit();
        input.value = '';
      },
      error: err => {
        this.uploadingKey = null;
        alert(err?.error?.message || 'Upload file thất bại.');
        input.value = '';
      }
    });
  }

  static createEmptyGroup(sortOrder = 1, partNumber = 5): QuestionGroupUpsertDto {
    const skill = partNumber <= 4 ? 'Listening' : 'Reading';
    return {
      partNumber,
      skill,
      title: `Part ${partNumber}`,
      directions: '',
      passageContent: '',
      audioUrl: '',
      imageUrl: '',
      transcript: '',
      sortOrder,
      questions: [ToeicGroupBuilderComponent.createEmptyQuestion(1)]
    };
  }

  static createEmptyQuestion(questionNumber: number): ToeicQuestionUpsertDto {
    return {
      questionNumber,
      questionType: 'SingleChoice',
      questionText: '',
      audioUrl: '',
      imageUrl: '',
      explanation: '',
      answers: [
        { optionLabel: 'A', answerText: '', isCorrect: true },
        { optionLabel: 'B', answerText: '', isCorrect: false },
        { optionLabel: 'C', answerText: '', isCorrect: false },
        { optionLabel: 'D', answerText: '', isCorrect: false }
      ]
    };
  }

  addGroup(partNumber = 5): void {
    const nextSort = this.groups.length + 1;
    const newGroup = ToeicGroupBuilderComponent.createEmptyGroup(nextSort, partNumber);
    this.groups.push(newGroup);
    this.renumberQuestions();
    this.emit();
  }

  removeGroup(groupIdx: number): void {
    this.groups.splice(groupIdx, 1);
    this.groups.forEach((g, idx) => (g.sortOrder = idx + 1));
    this.renumberQuestions();
    this.emit();
  }

  onPartChanged(group: QuestionGroupUpsertDto): void {
    group.partNumber = Number(group.partNumber);
    group.skill = group.partNumber <= 4 ? 'Listening' : 'Reading';
    if (!group.title || group.title.startsWith('Part ')) {
      group.title = `Part ${group.partNumber}`;
    }
    this.emit();
  }

  addQuestion(groupIdx: number): void {
    const group = this.groups[groupIdx];
    const nextNum = this.getTotalQuestionCount() + 1;
    group.questions.push(ToeicGroupBuilderComponent.createEmptyQuestion(nextNum));
    this.renumberQuestions();
    this.emit();
  }

  removeQuestion(groupIdx: number, questionIdx: number): void {
    this.groups[groupIdx].questions.splice(questionIdx, 1);
    this.renumberQuestions();
    this.emit();
  }

  setCorrectAnswer(question: ToeicQuestionUpsertDto, correctIdx: number): void {
    question.answers.forEach((a, idx) => {
      a.isCorrect = idx === correctIdx;
    });
    this.emit();
  }

  getCorrectIndex(question: ToeicQuestionUpsertDto): number {
    const idx = question.answers.findIndex(a => a.isCorrect);
    return idx >= 0 ? idx : 0;
  }

  importCsvToGroup(groupIdx: number): void {
    const raw = (this.csvDrafts[groupIdx] || '').trim();
    if (!raw) return;

    const lines = raw.split('\n').map(r => r.trim()).filter(Boolean);
    const parsed: ToeicQuestionUpsertDto[] = [];

    for (const line of lines) {
      const cols = line.split(',').map(c => c.trim());
      if (cols.length < 6) continue;
      const correct = (cols[5] || 'A').toUpperCase();
      parsed.push({
        questionNumber: 0,
        questionType: 'SingleChoice',
        questionText: cols[0],
        explanation: cols[6] || '',
        answers: [
          { optionLabel: 'A', answerText: cols[1], isCorrect: correct === 'A' },
          { optionLabel: 'B', answerText: cols[2], isCorrect: correct === 'B' },
          { optionLabel: 'C', answerText: cols[3], isCorrect: correct === 'C' },
          { optionLabel: 'D', answerText: cols[4], isCorrect: correct === 'D' }
        ]
      });
    }

    if (parsed.length === 0) {
      alert('Không parse được dòng CSV nào. Định dạng: question, optA, optB, optC, optD, A|B|C|D, explanation(optional)');
      return;
    }

    const group = this.groups[groupIdx];
    const onlyEmptyPlaceholder = group.questions.length === 1 && !group.questions[0].questionText?.trim();
    if (onlyEmptyPlaceholder) {
      group.questions = parsed;
    } else {
      group.questions.push(...parsed);
    }

    this.csvDrafts[groupIdx] = '';
    this.renumberQuestions();
    this.emit();
  }

  private renumberQuestions(): void {
    let n = 1;
    for (const g of this.groups) {
      for (const q of g.questions) {
        q.questionNumber = n++;
      }
    }
  }

  private getTotalQuestionCount(): number {
    return this.groups.reduce((sum, g) => sum + g.questions.length, 0);
  }

  private emit(): void {
    this.groupsChange.emit(this.groups);
  }
}
