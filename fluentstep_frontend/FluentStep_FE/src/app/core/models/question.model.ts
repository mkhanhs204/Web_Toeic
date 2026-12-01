export type QuestionType = 'single' | 'multi' | 'true_false';

export interface Question {
  id: number;
  testId: number;
  questionText: string;
  questionType: QuestionType;
  audioUrl?: string;
  imageUrl?: string;
}
