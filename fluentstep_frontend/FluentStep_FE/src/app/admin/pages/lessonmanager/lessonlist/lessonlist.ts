import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Lesson } from '../../../../core/models/lesson.model';
import { Section } from '../../../../core/models/section.model';
import { Level } from '../../../../core/models/level.model';
import { LessonService } from '../../../../core/services/lesson.service';
import { SectionService } from '../../../../core/services/section.service';
import { LevelService } from '../../../../core/services/level.service';

@Component({
  selector: 'app-lessonlist',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './lessonlist.html',
  styleUrls: ['./lessonlist.css'],
})
export class Lessonlist implements OnInit {
  levels: Level[] = [];
  levelLessons: { [levelId: number]: Lesson[] } = {};
  lessonSections: { [lessonId: number]: Section[] } = {};
  loading = false;
  error: string | null = null;

  expandedLevelId: number | null = null;
  expandedLessonId: number | null = null;

  editingLessonId: number | null = null;
  editingSectionId: number | null = null;

  constructor(
    private levelService: LevelService,
    private lessonService: LessonService,
    private sectionService: SectionService
  ) {}

  ngOnInit(): void {
    this.loadLevels();
  }

  // ===============================
  // LOAD LEVELS -> LESSONS -> SECTIONS
  // ===============================
  loadLevels(): void {
    this.loading = true;
    this.error = null;

    this.levelService.getAll().subscribe({
      next: (levels: Level[]) => {
        this.levels = levels;

        levels.forEach(level => {
          if (!level.id) return;

          // load lesson theo level
          this.lessonService.getByLevel(level.id).subscribe({
            next: (lessons: Lesson[]) => {
              // Sắp xếp lesson theo sort_Order
              this.levelLessons[level.id!] = lessons.sort(
                (a, b) => (a.sort_Order ?? 0) - (b.sort_Order ?? 0)
              );

              // Load section cho mỗi lesson
              lessons.forEach(lesson => {
                if (!lesson.id) return;
                this.sectionService.getByLessonId(lesson.id).subscribe({
                  next: (sections: Section[]) => {
                    this.lessonSections[lesson.id!] = sections;
                  },
                  error: () =>
                    console.error(`Không tải được section cho lesson ${lesson.title}`)
                });
              });
            },
            error: () => console.error(`Không tải được lesson cho level ${level.title}`)
          });
        });

        this.loading = false;
      },
      error: () => {
        this.error = 'Không thể tải Levels';
        this.loading = false;
      }
    });
  }

  toggleLevel(levelId: number): void {
    this.expandedLevelId = this.expandedLevelId === levelId ? null : levelId;
  }

  toggleLesson(lessonId: number): void {
    this.expandedLessonId = this.expandedLessonId === lessonId ? null : lessonId;
  }

  // ===============================
  // LESSON CRUD
  // ===============================
  editLesson(lesson: Lesson): void {
    this.editingLessonId = lesson.id!;
  }

  cancelEditLesson(): void {
    this.editingLessonId = null;
    // Không reload toàn bộ, chỉ rollback edit
  }

  saveLesson(lesson: Lesson): void {
    // Giữ sort_Order nếu rỗng
    if (lesson.sort_Order === null || lesson.sort_Order === undefined) {
      const existingLesson = this.levelLessons[lesson.level_Id].find(l => l.id === lesson.id);
      if (existingLesson) {
        lesson.sort_Order = existingLesson.sort_Order;
      }
    }

    this.lessonService.update(lesson.id!, lesson).subscribe({
      next: () => {
        this.editingLessonId = null;
        // Load lại toàn bộ levels + lessons + sections
        this.loadLevels();
      },
      error: () => alert('❌ Cập nhật lesson thất bại!')
    });
  }

  deleteLesson(id: number): void {
    if (!confirm('Bạn có chắc muốn xóa Lesson này?')) return;
    this.lessonService.delete(id).subscribe({
      next: () => this.loadLevels(),
      error: () => alert('❌ Xóa thất bại!')
    });
  }

  // ===============================
  // SECTION CRUD
  // ===============================
  editSection(section: Section): void {
    this.editingSectionId = section.id!;
  }

  cancelEditSection(): void {
  this.editingSectionId = null;

  if (this.expandedLessonId) {
    this.sectionService.getByLessonId(this.expandedLessonId).subscribe({
      next: (sections) => {
        this.lessonSections[this.expandedLessonId!] = sections.sort(
          (a, b) => (a.sort_Order ?? 0) - (b.sort_Order ?? 0)
        );
      }
    });
  }
}

  saveSection(section: Section): void {

  // Nếu user xóa Sort_Order thì giữ lại sort cũ (fix lỗi undefined)
  if (section.sort_Order === null || section.sort_Order === undefined) {
    const existing = this.lessonSections[section.lesson_Id]?.find(s => s.id === section.id);
    if (existing) {
      section.sort_Order = existing.sort_Order;
    }
  }

  this.sectionService.update(section.id!, section).subscribe({
    next: () => {
      this.editingSectionId = null;

      // *Không load toàn list Levels*
      // Chỉ reload section thuộc Lesson đang sửa → nhẹ & chuẩn logic
      this.sectionService.getByLessonId(section.lesson_Id).subscribe({
        next: (updatedSections) => {
          this.lessonSections[section.lesson_Id] = updatedSections.sort(
            (a, b) => (a.sort_Order ?? 0) - (b.sort_Order ?? 0)
          );
        }
      });
    },
    error: () => alert('❌ Cập nhật section thất bại!')
  });
}

  deleteSection(sectionId: number): void {
    if (!confirm('Bạn có chắc muốn xóa Section này?')) return;
    this.sectionService.delete(sectionId).subscribe({
      next: () => this.loadLevels(),
      error: () => alert('❌ Xóa thất bại!')
    });
  }

  // thêm biến quản lý modal
showAddSectionModal = false;
currentLessonForAdd: Lesson | null = null;
newSectionData: Partial<Section> = {};

// Mở modal
openAddSectionModal(lesson: Lesson) {
  this.currentLessonForAdd = lesson;
  this.newSectionData = {
    title: '',
    video_Url: '',
    theory_Content: '',
    duration: 0,
    sort_Order: (this.lessonSections[lesson.id!] ?? []).length + 1
  };
  this.showAddSectionModal = true;
}

// Đóng modal
closeAddSectionModal() {
  this.showAddSectionModal = false;
  this.currentLessonForAdd = null;
}

// Thực hiện add Section
confirmAddSection() {
  if (!this.currentLessonForAdd) return;

  const lessonId = this.currentLessonForAdd.id!;
  const newSection: Section = {
    lesson_Id: lessonId,
    title: this.newSectionData.title || 'New Section',
    video_Url: this.newSectionData.video_Url || '',
    theory_Content: this.newSectionData.theory_Content || '',
    duration: this.newSectionData.duration ?? 0,
    sort_Order: this.newSectionData.sort_Order ?? ((this.lessonSections[lessonId]?.length ?? 0) + 1)
  };

  this.sectionService.create(newSection).subscribe({
    next: (created) => {
      if (!this.lessonSections[lessonId]) this.lessonSections[lessonId] = [];
      this.lessonSections[lessonId].push(created);
      this.lessonSections[lessonId].sort((a, b) => (a.sort_Order ?? 0) - (b.sort_Order ?? 0));
      this.closeAddSectionModal();
    },
    error: () => alert('❌ Tạo Section thất bại!')
  });
}

}
