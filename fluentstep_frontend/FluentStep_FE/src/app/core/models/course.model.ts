import { Level } from "./level.model";

export interface Course {
  id: number;
  title: string;
  description: string;
  thumbnail?: string;
  created_At: Date;
  levels?: Level[];
}
