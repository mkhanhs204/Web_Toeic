import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Section } from '../models/section.model';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class SectionService {

  private baseUrl = `${API_CONFIG.baseUrl}/Section`;

  constructor(private http: HttpClient) { }

  getAll(): Observable<Section[]> {
    return this.http.get<Section[]>(this.baseUrl);
  }

  getById(id: number): Observable<Section> {
    return this.http.get<Section>(`${this.baseUrl}/${id}`);
  }

  getByLessonId(lessonId: number): Observable<Section[]> {
    return this.http.get<Section[]>(`${this.baseUrl}/ByLesson/${lessonId}`);
  }

  create(section: Section): Observable<Section> {
    return this.http.post<Section>(this.baseUrl, section);
  }

  update(id: number, section: Section): Observable<Section> {
    return this.http.put<Section>(`${this.baseUrl}/${id}`, section);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
  // Hàm chuyển đổi YouTube URL thành embed URL
  getYouTubeEmbedUrl(url: string): string {
    if (!url) return '';
    
    // Xử lý các định dạng URL YouTube khác nhau
    const regExp = /^.*(youtu.be\/|v\/|u\/\w\/|embed\/|watch\?v=|&v=)([^#&?]*).*/;
    const match = url.match(regExp);
    const videoId = (match && match[2].length === 11) ? match[2] : null;
    
    if (videoId) {
      return `https://www.youtube.com/embed/${videoId}`;
    }
    
    return url;
  }
  // Hàm chuyển đổi link driver 
  getDriveEmbedUrl(url: string): string {
  if (!url) return '';

  // Lấy ID từ link Google Drive
  const regex = /\/d\/(.*?)\//;
  const match = url.match(regex);

  if (match && match[1]) {
    const fileId = match[1];
    return `https://drive.google.com/file/d/${fileId}/preview`;
  }

  return url;
}
}
