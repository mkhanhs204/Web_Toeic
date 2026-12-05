import { Component, OnInit } from '@angular/core';
import { LessonBundleService } from '../../../../core/services/lesson-bundle.service';
import { LevelService } from '../../../../core/services/level.service';
import { MediaService } from '../../../../core/services/media.service';
import { CreateLessonBundleDto, CreateSectionDto } from '../../../../core/models/lesson-bundle.model';
import { LessonVocabularyUpsert } from '../../../../core/models/lesson.model';
import { Level } from '../../../../core/models/level.model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-addlesson',
  imports: [FormsModule, CommonModule],
  templateUrl: './addlesson.html',
  styleUrls: ['./addlesson.css'],
})
export class Addlesson implements OnInit {
  levelId: number = 0;
  title: string = '';
  dayNumber: number = 1;
  skill: string = 'Grammar';
  estimatedMinutes: number = 25;
  readonly skillOptions: string[] = ['General', 'Grammar', 'Vocabulary', 'Listening', 'Reading'];

  sections: CreateSectionDto[] = [];
  vocabularies: LessonVocabularyUpsert[] = [];
  levels: Level[] = [];

  successMessage: string = '';
  errorMessage: string = '';

  uploadingSectionIdx: number | null = null;

  constructor(
    private lessonBundleService: LessonBundleService,
    private levelService: LevelService,
    private mediaService: MediaService
  ) {
    this.addSection();
  }

  ngOnInit() {
    this.loadLevels();
  }

  loadLevels() {
    this.levelService.getAll().subscribe({
      next: (res) => {
        this.levels = res;
      },
      error: (err) => {
        console.error('Không load được Level', err);
      }
    });
  }

  addSection() {
    this.sections.push({
      title: '',
      video_Url: '',
      document_Url: '',
      theory_Content: '',
      duration: 0
    });
  }

  onUploadSectionPdf(event: Event, index: number) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.uploadingSectionIdx = index;
    this.mediaService.uploadFile(file, 'documents').subscribe({
      next: res => {
        this.sections[index].document_Url = res.url;
        this.uploadingSectionIdx = null;
        input.value = '';
      },
      error: err => {
        this.uploadingSectionIdx = null;
        this.errorMessage = err?.error?.message || 'Upload file PDF thất bại.';
        input.value = '';
      }
    });
  }

  removeSection(index: number) {
    this.sections.splice(index, 1);
  }

  addVocabulary() {
    this.vocabularies.push({
      word: '',
      phonetic: '',
      partOfSpeech: 'noun',
      meaningVi: '',
      exampleSentence: '',
      audioUrl: '',
      sortOrder: this.vocabularies.length + 1
    });
  }

  removeVocabulary(index: number) {
    this.vocabularies.splice(index, 1);
  }

  onSubmit() {
    const validVocabs = this.vocabularies
      .filter(v => v.word.trim() && v.meaningVi.trim())
      .map((v, idx) => ({ ...v, sortOrder: idx + 1 }));

    const dto: CreateLessonBundleDto = {
      level_Id: Number(this.levelId),
      title: this.title,
      dayNumber: this.dayNumber,
      skill: this.skill,
      estimatedMinutes: this.estimatedMinutes,
      sections: this.sections,
      vocabularies: validVocabs
    };

    this.lessonBundleService.createLessonBundle(dto).subscribe({
      next: res => {
        this.successMessage = res?.message || 'Tạo Lesson + Sections thành công!';
        this.errorMessage = '';
        this.title = '';
        this.levelId = 0;
        this.dayNumber = 1;
        this.skill = 'Grammar';
        this.estimatedMinutes = 25;
        this.sections = [];
        this.vocabularies = [];
        this.addSection();
      },
      error: err => {
        this.errorMessage = err?.error?.message || err?.error?.error || 'Có lỗi xảy ra';
        this.successMessage = '';
      }
    });
  }
}
