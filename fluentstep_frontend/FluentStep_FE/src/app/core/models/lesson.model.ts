export interface Lesson {
  id?: number;       // optional vì khi create chưa có id
  level_Id: number;
  title: string;
  sort_Order: number;
  dayNumber?: number;
  skill?: string;
  estimatedMinutes?: number;
  sections?: any[];
}

export interface LessonVocabulary {
  id: number;
  lessonId: number;
  word: string;
  phonetic?: string;
  partOfSpeech?: string;
  meaningVi: string;
  exampleSentence?: string;
  audioUrl?: string;
  sortOrder: number;
}

export interface LessonVocabularyUpsert {
  word: string;
  phonetic?: string;
  partOfSpeech?: string;
  meaningVi: string;
  exampleSentence?: string;
  audioUrl?: string;
  sortOrder?: number;
}
