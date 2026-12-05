export interface Section {
  id?: number;
  lesson_Id: number;
  title: string;
  video_Url: string;
  document_Url?: string;
  theory_Content: string;
  sort_Order: number;
  duration: number;
}
