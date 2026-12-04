import { Component, OnInit } from '@angular/core';
import { LessonBundleService } from '../../../../core/services/lesson-bundle.service';
import { LevelService } from '../../../../core/services/level.service';
import { CreateLessonBundleDto, CreateSectionDto } from '../../../../core/models/lesson-bundle.model';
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
  sections: CreateSectionDto[] = [];

  levels: Level[] = []; // <-- list Level từ API

  successMessage: string = '';
  errorMessage: string = '';

  constructor(
    private lessonBundleService: LessonBundleService,
    private levelService: LevelService
  ) {
    this.addSection(); // mặc định 1 section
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
      theory_Content: '',
      duration: 0
    });
  }

  removeSection(index: number) {
    this.sections.splice(index, 1);
  }

  onSubmit() {
    const dto: CreateLessonBundleDto = {
      level_Id: this.levelId,
      title: this.title,
      sections: this.sections
    };
    this.lessonBundleService.createLessonBundle(dto).subscribe({
      next: res => {
        this.successMessage = res.message;
        this.errorMessage = '';
        this.title = '';
        this.levelId = 0;
        this.sections = [];
        this.addSection();
      },
      error: err => {
        this.errorMessage = err?.error?.message || err?.error?.error || 'Có lỗi xảy ra';
        this.successMessage = '';
      }
    });
  }
}
