import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DashboardStats } from '../models/DashboardStats.model';
import { API_CONFIG } from '../config/api.config';



@Injectable({
  providedIn: 'root'
})
export class StatsService {
  private apiUrl = `${API_CONFIG.baseUrl}/Stats/dashboard`; // endpoint C# backend

  constructor(private http: HttpClient) {}

  getDashboardStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(this.apiUrl);
  }
}
