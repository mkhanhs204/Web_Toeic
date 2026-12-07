import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api.config';

export interface UserProfile {
  id: number;
  full_Name: string;
  email: string;
  role: string;
  authProvider: string;
  avatarUrl?: string | null;
  targetScore?: number | null;
  hasPassword: boolean;
  createdAt: string;
}

export interface UpdateProfilePayload {
  full_Name: string;
  avatarUrl?: string | null;
  targetScore?: number | null;
}

export interface ChangePasswordPayload {
  currentPassword?: string | null;
  newPassword: string;
  confirmPassword: string;
}

export interface AvatarUploadResult {
  url: string;
  relativePath: string;
  fileName: string;
  size: number;
}

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
  private readonly profileUrl = `${API_CONFIG.baseUrl}/profile`;
  private readonly mediaUrl = `${API_CONFIG.baseUrl}/media`;

  constructor(private http: HttpClient) {}

  getMyProfile(): Observable<UserProfile> {
    return this.http.get<UserProfile>(`${this.profileUrl}/me`);
  }

  updateMyProfile(payload: UpdateProfilePayload): Observable<UserProfile> {
    return this.http.put<UserProfile>(`${this.profileUrl}/me`, payload);
  }

  changePassword(payload: ChangePasswordPayload): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(`${this.profileUrl}/change-password`, payload);
  }

  uploadAvatar(file: File): Observable<AvatarUploadResult> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<AvatarUploadResult>(`${this.mediaUrl}/upload-avatar`, formData);
  }
}
