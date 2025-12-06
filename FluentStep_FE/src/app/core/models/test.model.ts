// src/app/models/test.model.ts
export interface TestUploadDto {
  level_Id: number;
  lesson_Id?: number;
  title: string;
  timeLimit: number;
  description: string;
  questions: QuestionDto[];
}

export interface QuestionDto {
  id: number;
  questionText: string;
  answers: AnswerDto[];
}

export interface AnswerDto {
  id?: number;
  answerText: string;
  isCorrect: boolean;
}

export interface TestDto {
  level_Id: number;
  lesson_Id: number;
  course_Id: number;
  timeLimit: number;
  id: number;
  title: string;
  description: string;
  createdAt: string;
  questions: QuestionDto[];
}
