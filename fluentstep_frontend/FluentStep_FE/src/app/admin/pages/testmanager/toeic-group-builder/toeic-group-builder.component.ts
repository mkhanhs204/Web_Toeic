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

  onQuestionTypeChanged(question: ToeicQuestionUpsertDto): void {
    if (question.questionType === 'FillInBlank') {
      const existingText =
        question.answers?.find((a) => a.isCorrect)?.answerText ||
        question.answers?.[0]?.answerText ||
        '';
      question.answers = [{ optionLabel: 'FILL', answerText: existingText, isCorrect: true }];
    } else {
      question.questionType = 'SingleChoice';
      if (!question.answers || question.answers.length < 2 || question.answers[0]?.optionLabel === 'FILL') {
        const firstText = question.answers?.[0]?.optionLabel === 'FILL' ? question.answers[0].answerText : '';
        question.answers = [
          { optionLabel: 'A', answerText: firstText, isCorrect: true },
          { optionLabel: 'B', answerText: '', isCorrect: false },
          { optionLabel: 'C', answerText: '', isCorrect: false },
          { optionLabel: 'D', answerText: '', isCorrect: false }
        ];
      }
    }
    this.emit();
  }

  getCorrectIndex(question: ToeicQuestionUpsertDto): number {
    const idx = question.answers.findIndex(a => a.isCorrect);
    return idx >= 0 ? idx : 0;
  }

  importCsvToGroup(groupIdx: number): void {
    const raw = (this.csvDrafts[groupIdx] || '').trim();
    if (!raw) return;

    const parsed: ToeicQuestionUpsertDto[] = raw.startsWith('[') || raw.startsWith('{')
      ? this.parseJsonQuestions(raw)
      : this.parseCsvQuestions(raw);

    if (parsed.length === 0) {
      alert(
        'Không parse được dữ liệu. Hỗ trợ:\n' +
        '1) JSON array: [{"type":"SingleChoice"|"FillInBlank","question":"...","options":[...],"correct":"A","answer":"...","explanation":"..."}]\n' +
        '2) CSV Trắc nghiệm: question, optA, optB, optC, optD, A|B|C|D, explanation\n' +
        '3) CSV Điền từ: FILL, question, correct_answer, explanation'
      );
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

  private parseJsonQuestions(raw: string): ToeicQuestionUpsertDto[] {
    try {
      const data = JSON.parse(raw);
      const items: any[] = Array.isArray(data) ? data : [data];
      const parsed: ToeicQuestionUpsertDto[] = [];

      for (const item of items) {
        const qText = String(item?.question ?? item?.questionText ?? '').trim();
        const rawType = String(item?.type ?? item?.questionType ?? '').toLowerCase();
        const isFill = rawType.includes('fill') || (!Array.isArray(item?.options) && !Array.isArray(item?.answers) && !!item?.answer);
        const explanation = String(item?.explanation ?? '').trim();

        if (isFill) {
          const answerText = String(item?.answer ?? item?.correctAnswer ?? item?.answers?.[0]?.answerText ?? '').trim();
          if (!qText && !answerText) continue;
          parsed.push({
            questionNumber: 0,
            questionType: 'FillInBlank',
            questionText: qText,
            explanation,
            answers: [{ optionLabel: 'FILL', answerText, isCorrect: true }]
          });
        } else {
          const opts: string[] = Array.isArray(item?.options)
            ? item.options.map((o: any) => String(o ?? '').trim())
            : Array.isArray(item?.answers)
              ? item.answers.map((a: any) => String(a?.answerText ?? a ?? '').trim())
              : [];
          if (opts.length < 2) continue;

          const correctKey = String(item?.correct ?? item?.correctOption ?? 'A').trim().toUpperCase();
          const labels = ['A', 'B', 'C', 'D', 'E', 'F'];
          const answers = opts.map((text, idx) => {
            const label = labels[idx] || String(idx + 1);
            const isFromObj = Array.isArray(item?.answers) && Boolean(item.answers[idx]?.isCorrect);
            return {
              optionLabel: label,
              answerText: text,
              isCorrect: isFromObj || label === correctKey
            };
          });
          if (!answers.some((a) => a.isCorrect)) {
            answers[0].isCorrect = true;
          }
          parsed.push({
            questionNumber: 0,
            questionType: 'SingleChoice',
            questionText: qText,
            explanation,
            answers
          });
        }
      }
      return parsed;
    } catch {
      return [];
    }
  }

  onImportFileSelected(event: Event, groupIdx: number): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = () => {
      const content = typeof reader.result === 'string' ? reader.result : '';
      this.csvDrafts[groupIdx] = content.replace(/^\uFEFF/, '');
      this.importCsvToGroup(groupIdx);
      input.value = '';
    };
    reader.onerror = () => {
      alert('Không đọc được nội dung file.');
      input.value = '';
    };
    reader.readAsText(file, 'UTF-8');
  }

  downloadSampleCsv(): void {
    const sample = [
      'type,question,optA,optB,optC,optD,correct_or_answer,explanation',
      'SingleChoice,"Yesterday, she ____ to the office early.",go,goes,went,going,C,"Quá khứ đơn với Yesterday"',
      'FILL,"They ____ English every morning.",,,,study|learn,"Hiện tại đơn chủ ngữ số nhiều"'
    ].join('\n');

    const blob = new Blob(['\uFEFF' + sample], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'fluentstep-questions-sample.csv';
    a.click();
    URL.revokeObjectURL(url);
  }

  private parseCsvQuestions(raw: string): ToeicQuestionUpsertDto[] {
    const clean = raw.replace(/^\uFEFF/, '').replace(/\r\n/g, '\n').replace(/\r/g, '\n');
    const lines = clean.split('\n').map(r => r.trim()).filter(Boolean);
    const parsed: ToeicQuestionUpsertDto[] = [];

    for (let li = 0; li < lines.length; li++) {
      const cols = this.splitCsvLine(lines[li]);
      if (cols.length === 0) continue;

      const firstCol = cols[0].toLowerCase();
      if (li === 0 && (firstCol === 'type' || firstCol === 'question' || firstCol === 'question_text')) {
        continue;
      }

      if (firstCol === 'fill' || firstCol === 'fillinblank') {
        const qText = cols[1] || '';
        // Support both:
        // 1) FILL, question, answer, explanation (4 cols)
        // 2) FILL, question, , , , , answer, explanation (8 cols matching sample template)
        const hasEightCols = cols.length >= 7 && !cols[2] && !cols[3] && !cols[4] && !cols[5];
        const answerText = (hasEightCols ? cols[6] : cols[2]) || '';
        const explanation = (hasEightCols ? cols[7] : cols[3]) || '';
        if (!qText && !answerText) continue;

        parsed.push({
          questionNumber: 0,
          questionType: 'FillInBlank',
          questionText: qText,
          explanation,
          answers: [{ optionLabel: 'FILL', answerText, isCorrect: true }]
        });
        continue;
      }

      if (firstCol === 'singlechoice' || firstCol === 'choice') {
        if (cols.length < 7) continue;
        const correct = (cols[6] || 'A').toUpperCase();
        parsed.push({
          questionNumber: 0,
          questionType: 'SingleChoice',
          questionText: cols[1],
          explanation: cols[7] || '',
          answers: [
            { optionLabel: 'A', answerText: cols[2], isCorrect: correct === 'A' },
            { optionLabel: 'B', answerText: cols[3], isCorrect: correct === 'B' },
            { optionLabel: 'C', answerText: cols[4], isCorrect: correct === 'C' },
            { optionLabel: 'D', answerText: cols[5], isCorrect: correct === 'D' }
          ]
        });
        continue;
      }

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
    return parsed;
  }

  private splitCsvLine(line: string): string[] {
    const result: string[] = [];
    let current = '';
    let inQuotes = false;

    for (let i = 0; i < line.length; i++) {
      const ch = line[i];
      if (ch === '"') {
        if (inQuotes && line[i + 1] === '"') {
          current += '"';
          i++;
        } else {
          inQuotes = !inQuotes;
        }
      } else if (ch === ',' && !inQuotes) {
        result.push(current.trim());
        current = '';
      } else {
        current += ch;
      }
    }
    result.push(current.trim());
    return result;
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
