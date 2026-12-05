import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_CONFIG } from '../config/api.config';

export interface MediaUploadResult {
  url: string;
  relativePath: string;
  fileName: string;
  size: number;
}

@Injectable({
  providedIn: 'root'
})
export class MediaService {
  private readonly baseUrl = `${API_CONFIG.baseUrl}/Media`;

  constructor(private http: HttpClient) {}

  uploadFile(file: File, category: 'documents' | 'audio' | 'images' = 'documents'): Observable<MediaUploadResult> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<MediaUploadResult>(`${this.baseUrl}/upload?category=${encodeURIComponent(category)}`, formData);
  }

  extractDriveFileId(url?: string | null): string | null {
    if (!url) return null;
    const matchPath = url.match(/\/d\/([a-zA-Z0-9_-]+)/);
    if (matchPath?.[1]) return matchPath[1];
    const matchQuery = url.match(/[?&]id=([a-zA-Z0-9_-]+)/);
    if (matchQuery?.[1]) return matchQuery[1];
    return null;
  }

  /** Converts Google Drive share URL or relative /uploads/... URL into an embeddable preview URL (for Video / PDF iframe). */
  toEmbedUrl(url?: string | null): string {
    if (!url) return '';
    const trimmed = url.trim();
    if (trimmed.includes('drive.google.com')) {
      const id = this.extractDriveFileId(trimmed);
      if (id) return `https://drive.google.com/file/d/${id}/preview`;
    }
    return this.resolveBackendMediaUrl(trimmed);
  }

  /** Converts Google Drive share URL or relative /uploads/... URL into a direct media src (for <img> / <audio>). */
  toDirectMediaUrl(url?: string | null): string {
    if (!url) return '';
    const trimmed = url.trim();
    if (trimmed.includes('drive.google.com')) {
      const id = this.extractDriveFileId(trimmed);
      if (id) return `https://drive.google.com/uc?export=download&id=${id}`;
    }
    return this.resolveBackendMediaUrl(trimmed);
  }

  private resolveBackendMediaUrl(url: string): string {
    if (url.startsWith('/uploads/')) {
      const origin = API_CONFIG.baseUrl.replace(/\/api\/?$/i, '');
      return `${origin}${url}`;
    }
    return url;
  }
}
