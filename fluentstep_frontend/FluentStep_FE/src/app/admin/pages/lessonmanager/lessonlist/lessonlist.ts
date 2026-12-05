import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Lesson, LessonVocabulary, LessonVocabularyUpsert } from '../../../../core/models/lesson.model';
import { Section } from '../../../../core/models/section.model';
import { Level } from '../../../../core/models/level.model';
import { LessonService } from '../../../../core/services/lesson.service';
import { SectionService } from '../../../../core/services/section.service';
import { LevelService } from '../../../../core/services/level.service';
import { MediaService } from '../../../../core/services/media.service';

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
  readonly skillOptions: string[] = ['General', 'Grammar', 'Vocabulary', 'Listening', 'Reading'];

  // Vocabulary Manager Modal state
  showVocabModal = false;
  currentLessonForVocab: Lesson | null = null;
  lessonVocabularies: LessonVocabulary[] = [];
  vocabLoading = false;
  editingVocabId: number | null = null;
  vocabForm: LessonVocabularyUpsert = {
    word: '',
    phonetic: '',
    partOfSpeech: 'noun',
    meaningVi: '',
    exampleSentence: '',
    audioUrl: '',
    sortOrder: 1
  };

  uploadingPdf = false;

  constructor(
    private levelService: LevelService,
    private lessonService: LessonService,
    private sectionService: SectionService,
    private mediaService: MediaService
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
    document_Url: '',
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
    document_Url: this.newSectionData.document_Url || '',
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

  uploadPdfForSection(event: Event, target: Partial<Section>): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.uploadingPdf = true;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: res => {
        target.document_Url = res.url;
        this.uploadingPdf = false;
        input.value = '';
      },
      error: err => {
        this.uploadingPdf = false;
        alert(err?.error?.message || 'Upload PDF thất bại!');
        input.value = '';
      }
    });
  }

  // ===============================
  // VOCABULARY (FLASHCARD) MODAL
  // ===============================
  openVocabModal(lesson: Lesson): void {
    this.currentLessonForVocab = lesson;
    this.showVocabModal = true;
    this.resetVocabForm();
    this.loadVocabularies(lesson.id!);
  }

  closeVocabModal(): void {
    this.showVocabModal = false;
    this.currentLessonForVocab = null;
    this.lessonVocabularies = [];
    this.resetVocabForm();
  }

  loadVocabularies(lessonId: number): void {
    this.vocabLoading = true;
    this.lessonService.getVocabularies(lessonId).subscribe({
      next: (items) => {
        this.lessonVocabularies = items;
        this.vocabForm.sortOrder = items.length + 1;
        this.vocabLoading = false;
      },
      error: () => {
        this.lessonVocabularies = [];
        this.vocabLoading = false;
      }
    });
  }

  editVocab(item: LessonVocabulary): void {
    this.editingVocabId = item.id;
    this.vocabForm = {
      word: item.word,
      phonetic: item.phonetic || '',
      partOfSpeech: item.partOfSpeech || '',
      meaningVi: item.meaningVi,
      exampleSentence: item.exampleSentence || '',
      audioUrl: item.audioUrl || '',
      sortOrder: item.sortOrder
    };
  }

  resetVocabForm(): void {
    this.editingVocabId = null;
    this.vocabForm = {
      word: '',
      phonetic: '',
      partOfSpeech: 'noun',
      meaningVi: '',
      exampleSentence: '',
      audioUrl: '',
      sortOrder: this.lessonVocabularies.length + 1
    };
  }

  saveVocab(): void {
    if (!this.currentLessonForVocab?.id) return;
    if (!this.vocabForm.word.trim() || !this.vocabForm.meaningVi.trim()) {
      alert('Vui lòng nhập Từ vựng và Nghĩa tiếng Việt.');
      return;
    }

    const lessonId = this.currentLessonForVocab.id;
    if (this.editingVocabId) {
      this.lessonService.updateVocabulary(this.editingVocabId, this.vocabForm).subscribe({
        next: () => {
          this.resetVocabForm();
          this.loadVocabularies(lessonId);
        },
        error: () => alert('Cập nhật từ vựng thất bại!')
      });
    } else {
      this.lessonService.addVocabulary(lessonId, this.vocabForm).subscribe({
        next: () => {
          this.resetVocabForm();
          this.loadVocabularies(lessonId);
        },
        error: () => alert('Thêm từ vựng thất bại!')
      });
    }
  }

  deleteVocab(vocabId: number): void {
    if (!this.currentLessonForVocab?.id) return;
    if (!confirm('Xóa từ vựng này?')) return;

    const lessonId = this.currentLessonForVocab.id;
    this.lessonService.deleteVocabulary(vocabId).subscribe({
      next: () => this.loadVocabularies(lessonId),
      error: () => alert('Xóa từ vựng thất bại!')
    });
  }

}
