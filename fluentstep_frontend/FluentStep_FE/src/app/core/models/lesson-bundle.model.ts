// src/app/core/models/lesson-bundle.model.ts

export interface CreateSectionDto {
  title: string;
  video_Url: string;
  theory_Content: string;
  duration: number;
}

export interface CreateLessonBundleDto {
  level_Id: number;
  title: string;
  sections: CreateSectionDto[];
}
