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
  documentUrl?: string;
  createdAt: string;
  examType?: string;
  testType?: string;
  totalQuestions?: number;
  questions: QuestionDto[];
}

export interface ToeicAnswerDto {
  id: number;
  optionLabel: string;
  answerText: string;
  isCorrect: boolean;
}

export interface ToeicQuestionDto {
  id: number;
  questionNumber: number;
  questionType: string;
  questionText?: string;
  audioUrl?: string;
  imageUrl?: string;
  explanation?: string;
  answers: ToeicAnswerDto[];
}

export interface QuestionGroupDto {
  id: number;
  partNumber: number;
  skill: string;
  title?: string;
  directions?: string;
  passageContent?: string;
  audioUrl?: string;
  imageUrl?: string;
  transcript?: string;
  sortOrder: number;
  questions: ToeicQuestionDto[];
}

export interface ToeicTestViewDto {
  id: number;
  courseId?: number;
  levelId?: number;
  lessonId?: number;
  title: string;
  description?: string;
  documentUrl?: string;
  examType: string;
  testType: string;
  timeLimitMinutes: number;
  totalQuestions: number;
  passScore?: number;
  questionGroups: QuestionGroupDto[];
}

export interface ToeicAnswerUpsertDto {
  optionLabel?: string;
  answerText: string;
  isCorrect: boolean;
}

export interface ToeicQuestionUpsertDto {
  questionNumber: number;
  questionType?: string;
  questionText?: string;
  audioUrl?: string;
  imageUrl?: string;
  explanation?: string;
  answers: ToeicAnswerUpsertDto[];
}

export interface QuestionGroupUpsertDto {
  partNumber: number;
  skill?: string;
  title?: string;
  directions?: string;
  passageContent?: string;
  audioUrl?: string;
  imageUrl?: string;
  transcript?: string;
  sortOrder: number;
  questions: ToeicQuestionUpsertDto[];
}

export interface ToeicTestUpsertDto {
  courseId?: number | null;
  levelId?: number | null;
  lessonId?: number | null;
  title: string;
  description?: string;
  documentUrl?: string;
  examType: string;
  testType: string;
  timeLimitMinutes: number;
  passScore?: number | null;
  isPublished: boolean;
  questionGroups: QuestionGroupUpsertDto[];
}
