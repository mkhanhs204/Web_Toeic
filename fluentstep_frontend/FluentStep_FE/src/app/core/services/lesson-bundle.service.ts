
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateLessonBundleDto } from '../models/lesson-bundle.model';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class LessonBundleService {

  private apiUrl = `${API_CONFIG.baseUrl}/LessonBundle`;

  constructor(private http: HttpClient) {}

  createLessonBundle(dto: CreateLessonBundleDto): Observable<{ message: string, lessonId: number }> {
    return this.http.post<{ message: string, lessonId: number }>(
      `${this.apiUrl}/create`,
      dto
    );
  }
}
