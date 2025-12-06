export interface UserProgress {
  id: number;

  userId: number;
  courseId: number;
  levelId?: number | null;
  lessonId: number;
  sectionId: number;

  isCompleted: boolean;
  progressPercent?: number | null;       // 0–100%
  playbackPosition?: string | null;      // TimeSpan từ BE trả về dạng "hh:mm:ss"

  startedAt: string;                     // ISO Date
  lastUpdated: string;                   // ISO Date
  completedAt?: string | null;           // ISO Date hoặc null
}
