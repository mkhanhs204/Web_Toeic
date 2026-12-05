import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Lesson, LessonVocabulary, LessonVocabularyUpsert } from '../models/lesson.model';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class LessonService {

  private baseUrl = `${API_CONFIG.baseUrl}/Lesson`;

  constructor(private http: HttpClient) { }

  getAll(): Observable<Lesson[]> {
    return this.http.get<Lesson[]>(this.baseUrl);
  }

  getById(id: number): Observable<Lesson> {
    return this.http.get<Lesson>(`${this.baseUrl}/${id}`);
  }

  create(lesson: Lesson): Observable<Lesson> {
    return this.http.post<Lesson>(this.baseUrl, lesson);
  }

  update(id: number, lesson: Lesson): Observable<Lesson> {
    return this.http.put<Lesson>(`${this.baseUrl}/${id}`, lesson);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
  getByLevel(levelId: number): Observable<Lesson[]> {
    return this.http.get<Lesson[]>(`${this.baseUrl}/ByLevel/${levelId}`);
  }

  getVocabularies(lessonId: number): Observable<LessonVocabulary[]> {
    return this.http.get<LessonVocabulary[]>(`${this.baseUrl}/${lessonId}/vocabularies`);
  }

  addVocabulary(lessonId: number, payload: LessonVocabularyUpsert): Observable<LessonVocabulary> {
    return this.http.post<LessonVocabulary>(`${this.baseUrl}/${lessonId}/vocabularies`, payload);
  }

  updateVocabulary(vocabId: number, payload: LessonVocabularyUpsert): Observable<LessonVocabulary> {
    return this.http.put<LessonVocabulary>(`${this.baseUrl}/vocabularies/${vocabId}`, payload);
  }

  deleteVocabulary(vocabId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/vocabularies/${vocabId}`);
  }

}
