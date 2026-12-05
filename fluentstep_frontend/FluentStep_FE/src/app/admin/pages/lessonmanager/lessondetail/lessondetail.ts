import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { Lesson } from '../../../../core/models/lesson.model';
import { Section } from '../../../../core/models/section.model';
import { LessonService } from '../../../../core/services/lesson.service';
import { SectionService } from '../../../../core/services/section.service';
import { MediaService } from '../../../../core/services/media.service';

@Component({
  selector: 'app-lessondetail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './lessondetail.html',
  styleUrl: './lessondetail.css',
})
export class Lessondetail implements OnInit {
  lessonId = 0;
  lesson: Lesson | null = null;
  sections: Section[] = [];
  loading = true;
  uploading = false;
  message = '';

  newSection: Section = {
    lesson_Id: 0,
    title: '',
    video_Url: '',
    document_Url: '',
    theory_Content: '',
    sort_Order: 1,
    duration: 0
  };

  constructor(
    private route: ActivatedRoute,
    private lessonService: LessonService,
    private sectionService: SectionService,
    private mediaService: MediaService
  ) {}

  ngOnInit(): void {
    this.lessonId = Number(this.route.snapshot.paramMap.get('id')) || 0;
    if (this.lessonId > 0) {
      this.loadData();
    } else {
      this.loading = false;
    }
  }

  loadData(): void {
    this.loading = true;
    this.lessonService.getById(this.lessonId).subscribe({
      next: l => { this.lesson = l; },
      error: () => {}
    });
    this.sectionService.getByLessonId(this.lessonId).subscribe({
      next: items => {
        this.sections = [...items].sort((a, b) => (a.sort_Order ?? 0) - (b.sort_Order ?? 0));
        this.resetNewSection();
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  resetNewSection(): void {
    this.newSection = {
      lesson_Id: this.lessonId,
      title: '',
      video_Url: '',
      document_Url: '',
      theory_Content: '',
      sort_Order: this.sections.length + 1,
      duration: 0
    };
  }

  uploadPdf(event: Event, target: Section): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.uploading = true;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: res => {
        target.document_Url = res.url;
        this.uploading = false;
        input.value = '';
      },
      error: err => {
        this.uploading = false;
        alert(err?.error?.message || 'Upload PDF thất bại.');
        input.value = '';
      }
    });
  }

  addSection(): void {
    if (!this.newSection.title.trim()) {
      alert('Vui lòng nhập tiêu đề Section.');
      return;
    }
    this.sectionService.create(this.newSection).subscribe({
      next: () => {
        this.message = 'Đã thêm Section mới.';
        this.loadData();
      },
      error: err => alert(err?.error?.message || 'Tạo Section thất bại.')
    });
  }

  saveSection(section: Section): void {
    if (!section.id) return;
    this.sectionService.update(section.id, section).subscribe({
      next: () => {
        this.message = `Đã lưu Section "${section.title}".`;
        this.loadData();
      },
      error: err => alert(err?.error?.message || 'Cập nhật Section thất bại.')
    });
  }

  deleteSection(id?: number): void {
    if (!id || !confirm('Xóa Section này?')) return;
    this.sectionService.delete(id).subscribe({
      next: () => {
        this.message = 'Đã xóa Section.';
        this.loadData();
      },
      error: err => alert(err?.error?.message || 'Xóa Section thất bại.')
    });
  }
}
