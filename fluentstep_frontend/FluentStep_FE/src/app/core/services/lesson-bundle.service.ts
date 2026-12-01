
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateLessonBundleDto } from '../models/lesson-bundle.model';

@Injectable({
  providedIn: 'root'
})
export class LessonBundleService {

  private apiUrl = 'https://localhost:7170/api/LessonBundle'; 

  constructor(private http: HttpClient) {}

  createLessonBundle(dto: CreateLessonBundleDto): Observable<{ message: string, lessonId: number }> {
    return this.http.post<{ message: string, lessonId: number }>(
      `${this.apiUrl}/create`,
      dto
    );
  }
}
