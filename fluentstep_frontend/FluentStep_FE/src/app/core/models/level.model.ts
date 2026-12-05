import { Lesson } from "./lesson.model";

export interface Level {
  id?: number;
  course_Id?: number;
  title: string;
  description: string;
  difficulty: number;
  targetScore?: number;
  price?: number;
  sort_Order: number;
  is_Active: boolean;
  lessons?: Lesson[];
}
