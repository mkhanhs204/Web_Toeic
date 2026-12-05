import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  standalone: true,
  selector: 'app-upload-workflow-nav',
  imports: [CommonModule, RouterModule],
  template: `
    <div class="rounded-2xl border border-slate-200 bg-white p-3 sm:p-4 shadow-xs space-y-3">
      <div class="flex flex-wrap items-center justify-between gap-2">
        <div>
          <span class="text-[11px] font-extrabold uppercase tracking-wider text-[#0071F9]">
            Quy trình Upload Dữ liệu (Tách riêng từng bước)
          </span>
          <h1 class="text-xl sm:text-2xl font-black text-[#0A2540] mt-0.5">{{ pageTitle }}</h1>
          <p *ngIf="pageSubtitle" class="text-xs text-slate-500 mt-0.5">{{ pageSubtitle }}</p>
        </div>

        <a *ngIf="previewCourseId > 0"
           [routerLink]="['/users/viewcourse', previewCourseId]"
           target="_blank"
           class="inline-flex items-center gap-1.5 rounded-xl border border-blue-200 bg-blue-50 px-3.5 py-2 text-xs font-extrabold text-[#0071F9] hover:bg-blue-100 transition">
          <i class="fas fa-external-link-alt"></i>
          <span>Xem hiển thị User</span>
        </a>
      </div>

      <nav class="grid grid-cols-2 lg:grid-cols-4 gap-2 pt-2 border-t border-slate-100">
        <a routerLink="/admin/upload/levels"
           routerLinkActive="border-[#0071F9] bg-blue-50/80 text-[#0071F9] shadow-2xs"
           [routerLinkActiveOptions]="{ exact: true }"
           class="flex items-center gap-2.5 rounded-xl border border-slate-200 bg-slate-50/70 px-3.5 py-2.5 text-slate-700 hover:border-blue-300 transition">
          <span class="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-[#0071F9]/15 text-xs font-black text-[#0071F9]">1</span>
          <div class="min-w-0">
            <span class="block text-xs font-extrabold truncate">Thêm Level / Học phần</span>
            <span class="block text-[10px] text-slate-500 truncate">Chia chặng &amp; mảng học</span>
          </div>
        </a>

        <a routerLink="/admin/upload/lessons"
           routerLinkActive="border-[#0071F9] bg-blue-50/80 text-[#0071F9] shadow-2xs"
           [routerLinkActiveOptions]="{ exact: true }"
           class="flex items-center gap-2.5 rounded-xl border border-slate-200 bg-slate-50/70 px-3.5 py-2.5 text-slate-700 hover:border-blue-300 transition">
          <span class="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-indigo-100 text-xs font-black text-indigo-700">2</span>
          <div class="min-w-0">
            <span class="block text-xs font-extrabold truncate">Thêm Lesson / Bài học</span>
            <span class="block text-[10px] text-slate-500 truncate">Tên bài, Day, Kỹ năng</span>
          </div>
        </a>

        <a routerLink="/admin/upload/videos"
           routerLinkActive="border-[#0071F9] bg-blue-50/80 text-[#0071F9] shadow-2xs"
           [routerLinkActiveOptions]="{ exact: true }"
           class="flex items-center gap-2.5 rounded-xl border border-slate-200 bg-slate-50/70 px-3.5 py-2.5 text-slate-700 hover:border-blue-300 transition">
          <span class="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-sky-100 text-xs font-black text-sky-700">3</span>
          <div class="min-w-0">
            <span class="block text-xs font-extrabold truncate">Upload Video bài giảng</span>
            <span class="block text-[10px] text-slate-500 truncate">Dán link &amp; xem trước</span>
          </div>
        </a>

        <a routerLink="/admin/upload/documents"
           routerLinkActive="border-[#0071F9] bg-blue-50/80 text-[#0071F9] shadow-2xs"
           [routerLinkActiveOptions]="{ exact: true }"
           class="flex items-center gap-2.5 rounded-xl border border-slate-200 bg-slate-50/70 px-3.5 py-2.5 text-slate-700 hover:border-blue-300 transition">
          <span class="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-emerald-100 text-xs font-black text-emerald-700">4</span>
          <div class="min-w-0">
            <span class="block text-xs font-extrabold truncate">Upload Tài liệu (PDF)</span>
            <span class="block text-[10px] text-slate-500 truncate">PDF bài học &amp; đề thi</span>
          </div>
        </a>
      </nav>
    </div>
  `
})
export class UploadWorkflowNavComponent {
  @Input() pageTitle = '';
  @Input() pageSubtitle = '';
  @Input() previewCourseId = 1;
}
