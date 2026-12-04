import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { User } from '../models/user.model';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  // URL backend C# API
  private apiUrl = `${API_CONFIG.baseUrl}/users`;

  constructor(private http: HttpClient) { }

  // Lấy tất cả user
  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(this.apiUrl);
  }

  // Lấy user theo ID
  getUserById(id: number): Observable<User> {
    return this.http.get<User>(`${this.apiUrl}/${id}`);
  }

  // Tạo user mới
  createUser(user: Partial<User>): Observable<User> {
    return this.http.post<User>(this.apiUrl, user);
  }

  // Cập nhật user
  // user.service.ts
updateUser(id: number, user: Partial<User>): Observable<User> {
  return this.http.put<User>(`${this.apiUrl}/${id}`, user);
}


  // Xóa user
  deleteUser(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
