export interface Lesson {
  id: number;
  levelId: number;
  title: string;
  videoUrl?: string;
  transcript?: string;
  duration: number; // giây
  sortOrder: number;
}
