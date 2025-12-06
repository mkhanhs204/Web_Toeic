import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UserProgress } from '../models/user-progress.model';

@Injectable({
  providedIn: 'root'
})
export class UserProgressService {

  private baseUrl = 'https://localhost:7170/api/UserProgress';

  constructor(private http: HttpClient) {}

  getCourseProgress(userId: number, courseId: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/${userId}/course/${courseId}`);
  }

  getLessonProgress(userId: number, lessonId: number): Observable<UserProgress[]> {
    return this.http.get<UserProgress[]>(`${this.baseUrl}/${userId}/lesson/${lessonId}`);
  }

  getSectionProgress(userId: number, sectionId: number): Observable<UserProgress> {
    return this.http.get<UserProgress>(`${this.baseUrl}/${userId}/section/${sectionId}`);
  }

  updateProgress(dto: {
    userId: number;
    courseId: number;
    levelId?: number | null;
    lessonId: number;
    sectionId: number;
    isCompleted?: boolean;
    progressPercent?: number;
    playbackPosition?: string; // TimeSpan format: "hh:mm:ss"
  }): Observable<UserProgress> {
    return this.http.post<UserProgress>(`${this.baseUrl}/update`, dto);
  }

  completeSection(userId: number, sectionId: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/complete/${userId}/${sectionId}`, {});
  }
}
