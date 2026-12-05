// src/app/services/test.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TestDto, TestUploadDto, ToeicTestUpsertDto, ToeicTestViewDto } from '../models/test.model';  // Chú ý import TestUploadDto ở đây
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class TestService {
  private readonly baseUrl = `${API_CONFIG.baseUrl}/test`; // URL gốc của API

  constructor(private http: HttpClient) {}

  // POST api/test/courses/{courseId}/levels/{levelId}/lessons/{lessonId}/tests/upload
  uploadTest(courseId: number, levelId: number, lessonId: number, payload: TestUploadDto): Observable<TestDto> {
    return this.http.post<TestDto>(`${this.baseUrl}/courses/${courseId}/levels/${levelId}/lessons/${lessonId}/tests/upload`, payload);
  }
  
getDetails(id: number): Observable<TestUploadDto> {
    return this.http.get<TestUploadDto>(`${this.baseUrl}/details/${id}`);
  }

  // GET api/test/{id}
  getById(id: number): Observable<TestDto> {
    return this.http.get<TestDto>(`${this.baseUrl}/${id}`);
  }

  // GET api/test/lesson/{lessonId}
  getByLesson(lessonId: number): Observable<TestDto[]> {
    return this.http.get<TestDto[]>(`${this.baseUrl}/lesson/${lessonId}`);
  }

  // GET api/test/level/{levelId}
  getByLevel(levelId: number): Observable<TestDto[]> {
    return this.http.get<TestDto[]>(`${this.baseUrl}/level/${levelId}`);
  }

  // POST api/test
  create(payload: TestUploadDto): Observable<TestDto> {
    return this.http.post<TestDto>(this.baseUrl, payload);
  }

  // PUT api/test/{id}
  update(id: number, payload: TestUploadDto): Observable<TestDto> {
    return this.http.put<TestDto>(`${this.baseUrl}/${id}`, payload);
  }

  // DELETE api/test/{id}
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
  // GET api/test/{id}/toeic
  getToeicTest(id: number): Observable<ToeicTestViewDto> {
    return this.http.get<ToeicTestViewDto>(`${this.baseUrl}/${id}/toeic`);
  }

  // POST api/test/toeic
  createToeicTest(payload: ToeicTestUpsertDto): Observable<TestDto> {
    return this.http.post<TestDto>(`${this.baseUrl}/toeic`, payload);
  }

  // PUT api/test/{id}/toeic
  updateToeicTest(id: number, payload: ToeicTestUpsertDto): Observable<TestDto> {
    return this.http.put<TestDto>(`${this.baseUrl}/${id}/toeic`, payload);
  }

  // GET api/test - Lấy tất cả bài kiểm tra
  getAll(): Observable<TestDto[]> {
    return this.http.get<TestDto[]>(this.baseUrl);  // Truyền URL API để lấy tất cả bài test
  }

  }
