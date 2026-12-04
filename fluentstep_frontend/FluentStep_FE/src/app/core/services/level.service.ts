import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Level } from '../models/level.model'; 
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class LevelService {

  private baseUrl = `${API_CONFIG.baseUrl}/Level`;

  constructor(private http: HttpClient) { }

  getAll(): Observable<Level[]> {
    return this.http.get<Level[]>(this.baseUrl);
  }

  getById(id: number): Observable<Level> {
    return this.http.get<Level>(`${this.baseUrl}/${id}`);
  }

  getByCourse(courseId: number): Observable<Level[]> {
    return this.http.get<Level[]>(`${this.baseUrl}/ByCourse/${courseId}`);
  }

  create(level: Level): Observable<Level> {
    return this.http.post<Level>(this.baseUrl, level);
  }

  update(id: number, level: Level): Observable<Level> {
    return this.http.put<Level>(`${this.baseUrl}/${id}`, level);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
  
  restore(id: number): Observable<any> {
    return this.http.put(`${this.baseUrl}/restore/${id}`, {}); 
  }
}
