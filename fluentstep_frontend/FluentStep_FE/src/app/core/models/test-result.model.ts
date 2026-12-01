export interface AnswerDTO {
  questionId: number;
  answerId: number | null;
}

export interface TestResultDTO {
  userId: number;
  testId: number;
  score: number;
  submittedAt: string;  // ISO 8601 Date string
  answers: AnswerDTO[];
}
