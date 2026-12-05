import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  standalone: true,
  selector: 'app-topbar',
  imports: [CommonModule, RouterLink],
  templateUrl: './topbar.html',
  styleUrl: './topbar.css',
})
export class Topbar {
  pageTitle = 'Tổng quan hệ thống';

  constructor(
    private router: Router,
    private authService: AuthService
  ) {
    this.updateTitle(this.router.url);
    this.router.events.pipe(takeUntilDestroyed()).subscribe((ev) => {
      if (ev instanceof NavigationEnd) {
        this.updateTitle(ev.urlAfterRedirects);
      }
    });
  }

  private updateTitle(url: string): void {
    if (url.includes('/admin/upload/levels')) this.pageTitle = '1. Thêm & Quản lý Level (Học phần)';
    else if (url.includes('/admin/upload/lessons')) this.pageTitle = '2. Thêm & Quản lý Lesson (Bài học)';
    else if (url.includes('/admin/upload/videos')) this.pageTitle = '3. Upload Video bài giảng';
    else if (url.includes('/admin/upload/documents')) this.pageTitle = '4. Upload Tài liệu PDF';
    else if (url.includes('/admin/content-hub')) this.pageTitle = 'Tổng quan cấu trúc khóa học';
    else if (url.includes('/admin/tests') || url.includes('/admin/upload-test') || url.includes('/admin/testmanager')) this.pageTitle = 'Quản lý Đề thi';
    else if (url.includes('/admin/courses')) this.pageTitle = 'Quản lý Khóa học';
    else if (url.includes('/admin/users')) this.pageTitle = 'Quản lý Người dùng';
    else this.pageTitle = 'Tổng quan hệ thống';
  }

  get currentUser() {
    return this.authService.getCurrentUser();
  }

  get initials(): string {
    const name = this.currentUser?.full_Name?.trim();
    if (!name) return 'AD';
    const parts = name.split(/\s+/);
    if (parts.length >= 2) {
      return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase();
    }
    return name.slice(0, 2).toUpperCase();
  }

  toggleSidebar(): void {
    const sidebar = document.getElementById('sidebar');
    const main = document.querySelector('.main-content');
    if (window.innerWidth <= 900) {
      sidebar?.classList.toggle('mobile-open');
    } else {
      sidebar?.classList.toggle('collapsed');
      main?.classList.toggle('expanded');
    }
  }
}
