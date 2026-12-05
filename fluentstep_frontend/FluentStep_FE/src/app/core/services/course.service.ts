import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Course } from '../models/course.model';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class CourseService {
  private apiUrl = `${API_CONFIG.baseUrl}/Course`; // URL backend của course

  constructor(private http: HttpClient) {}

  // Lấy tất cả course
  getAll(): Observable<Course[]> {
    return this.http.get<Course[]>(this.apiUrl);
  }

  // Lấy course theo ID
  getById(id: number): Observable<Course> {
    return this.http.get<Course>(`${this.apiUrl}/${id}`);
  }

  // Tạo course mới
  create(course: Partial<Course>): Observable<Course> {
    return this.http.post<Course>(this.apiUrl, course);
  }

  // Cập nhật course
  update(id: number, course: Partial<Course>): Observable<Course> {
    return this.http.put<Course>(`${this.apiUrl}/${id}`, course);
  }

  // Xóa course
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
  getCourseWithDetails(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}/details`);
  }
  getFullCourseStructure(courseId: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/Test/check-seed`);
  }

  // Get first course with details (helper method)
  getFirstCourseWithDetails(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/first/details`);
  }

  seedDriveOutline(): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/seed-drive-outline`, {});
  }
}
