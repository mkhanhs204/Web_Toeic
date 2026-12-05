import { LessonVocabularyUpsert } from './lesson.model';

export interface CreateSectionDto {
  title: string;
  video_Url: string;
  document_Url?: string;
  theory_Content: string;
  duration: number;
}

export interface CreateLessonBundleDto {
  level_Id: number;
  title: string;
  dayNumber?: number;
  skill?: string;
  estimatedMinutes?: number;
  sections: CreateSectionDto[];
  vocabularies?: LessonVocabularyUpsert[];
}
