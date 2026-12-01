export interface Lesson {
  id?: number;       // optional vì khi create chưa có id
  level_Id: number;
  title: string;
  sort_Order: number;
  sections?: any[]
}
