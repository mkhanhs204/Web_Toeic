import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  standalone: true,
  selector: 'app-addtest',
  templateUrl: './addtest.html',
  styleUrls: ['./addtest.css'],
  imports: [CommonModule, FormsModule]
})
export class AddtestComponent {

  constructor(private router: Router, private http: HttpClient) {}

  // chuyển sang trang upload cho lesson
  navigateToAddLesson() {
    this.router.navigate(['/admin/upload-test-lesson']);
  }

  // chuyển sang trang upload cho level
  navigateToAddLevel() {
    this.router.navigate(['/admin/upload-test-level']);
  }

  // --- Mã xử lý upload (nếu còn dùng ngay trong màn Addtest) ---
  mode: 'none' | 'lesson' | 'level' = 'none';
  levels: Array<{ id: number; name: string }> = [];
  lessons: Array<{ id: number; name: string }> = [];
  selectedLevel: number | null = null;
  selectedLesson: number | null = null;
  file: File | null = null;
  uploading = false;
  private baseApi = '/api';

  showForm(mode: 'lesson' | 'level') {
    this.mode = mode;
    this.selectedLevel = null;
    this.selectedLesson = null;
    this.file = null;
    this.lessons = [];
    this.loadLevels();
  }

  cancelForm() {
    this.mode = 'none';
  }

  loadLevels(): void {
    this.http
      .get<Array<{ id: number; name: string }>>(`${this.baseApi}/levels`)
      .subscribe({
        next: (lv) => (this.levels = lv),
        error: () => alert('Không tải được danh sách level')
      });
  }

  onLevelChange(): void {
    this.lessons = [];
    this.selectedLesson = null;
    if (this.mode === 'lesson' && this.selectedLevel != null) {
      this.http
        .get<Array<{ id: number; name: string }>>(
          `${this.baseApi}/levels/${this.selectedLevel}/lessons`
        )
        .subscribe({
          next: (ls) => (this.lessons = ls),
          error: () => alert('Không tải được lesson cho level')
        });
    }
  }

  onFileSelected(e: Event): void {
    const input = e.target as HTMLInputElement;
    this.file = input.files && input.files[0] ? input.files[0] : null;
  }

  upload(): void {
    if (!this.selectedLevel || (this.mode === 'lesson' && !this.selectedLesson) || !this.file) {
      alert(
        'Vui lòng chọn level' +
          (this.mode === 'lesson' ? ' và lesson' : '') +
          ' và file'
      );
      return;
    }

    this.uploading = true;
    const fd = new FormData();
    fd.append('file', this.file as Blob);

    if (this.mode === 'lesson') {
      this.http
        .post(
          `${this.baseApi}/levels/${this.selectedLevel}/lessons/${this.selectedLesson}/tests/upload`,
          fd
        )
        .subscribe({
          next: () => {
            this.uploading = false;
            alert('Upload thành công (lesson)');
            this.cancelForm();
          },
          error: () => {
            this.uploading = false;
            alert('Upload thất bại');
          }
        });
    } else {
      this.http
        .post(
          `${this.baseApi}/levels/${this.selectedLevel}/final-test/upload`,
          fd
        )
        .subscribe({
          next: () => {
            this.uploading = false;
            alert('Upload thành công (level)');
            this.cancelForm();
          },
          error: () => {
            this.uploading = false;
            alert('Upload thất bại');
          }
        });
    }
  }
}
