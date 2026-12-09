export interface AnswerDTO {
  questionId: number;
  answerId: number | null;
  textAnswer?: string | null;
}

export interface TestResultDTO {
  userId: number;
  testId: number;
  score: number;
  submittedAt: string;  // ISO 8601 Date string
  answers: AnswerDTO[];
  totalQuestions?: number;
  correctCount?: number;
  listeningCorrect?: number;
  readingCorrect?: number;
  listeningScore?: number;
  readingScore?: number;
  totalScore?: number;
  isPassed?: boolean;
}
