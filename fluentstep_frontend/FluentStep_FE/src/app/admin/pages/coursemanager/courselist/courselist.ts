import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Course } from '../../../../core/models/course.model';
import { CourseService } from '../../../../core/services/course.service';
import { Level } from '../../../../core/models/level.model';
import { LevelService } from '../../../../core/services/level.service';
import { StageGroup, groupLevelsIntoStages } from '../../../../core/utils/stage-grouping.util';

@Component({
  standalone: true,
  selector: 'app-courselist',
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './courselist.html',
  styleUrl: './courselist.css',
})
export class Courselist implements OnInit {
  courses: Course[] = [];
  courseLevels: { [courseId: number]: Level[] } = {};
  courseStages: { [courseId: number]: StageGroup<Level>[] } = {};
  loading = false;
  error: string | null = null;
  notice = '';

  editingCourseId: number | null = null;
  editDraft = { title: '', description: '' };
  selectedLevels: Level[] = [];
  saving = false;

  constructor(
    private courseService: CourseService,
    private levelService: LevelService
  ) {}

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses(): void {
    this.loading = true;
    this.error = null;

    this.courseService.getAll().subscribe({
      next: (courses) => {
        this.courses = courses || [];

        this.courses.forEach((course) => {
          this.levelService.getByCourse(course.id).subscribe({
            next: (levels) => {
              const active = (levels || [])
                .filter((l) => l.is_Active === true)
                .sort((a, b) => a.sort_Order - b.sort_Order);
              this.courseLevels[course.id] = active;
              this.courseStages[course.id] = groupLevelsIntoStages(active);
            },
            error: () => {
              this.courseLevels[course.id] = [];
              this.courseStages[course.id] = [];
            }
          });
        });

        this.loading = false;
      },
      error: () => {
        this.error = 'Không thể tải danh sách khóa học.';
        this.loading = false;
      },
    });
  }

  startEdit(course: Course): void {
    this.editingCourseId = course.id;
    this.editDraft = {
      title: course.title,
      description: course.description || ''
    };
    this.selectedLevels = [...(this.courseLevels[course.id] || [])];
  }

  cancelEdit(): void {
    this.editingCourseId = null;
    this.selectedLevels = [];
  }

  removeLevel(level: Level): void {
    if (!confirm(`Gỡ học phần "${level.title}" khỏi khóa học khi bấm Lưu?`)) return;
    this.selectedLevels = this.selectedLevels.filter((l) => l.id !== level.id);
  }

  saveChangesInline(course: Course): void {
    if (!this.editDraft.title.trim()) {
      alert('Tên khóa học không được để trống.');
      return;
    }

    this.saving = true;
    const originalLevels = this.courseLevels[course.id] || [];
    const deletedLevels = originalLevels.filter(
      (l) => !this.selectedLevels.find((sl) => sl.id === l.id)
    );

    deletedLevels.forEach((level) => {
      if (level.id) {
        this.levelService.delete(level.id).subscribe({
          error: () => alert(`Xóa học phần "${level.title}" thất bại!`)
        });
      }
    });

    const updatedCourse: Course = {
      ...course,
      title: this.editDraft.title.trim(),
      description: this.editDraft.description.trim()
    };

    this.courseService.update(course.id, updatedCourse).subscribe({
      next: () => {
        this.saving = false;
        this.editingCourseId = null;
        this.notice = `Đã cập nhật khóa học "${updatedCourse.title}".`;
        this.loadCourses();
      },
      error: () => {
        this.saving = false;
        alert('Cập nhật khóa học thất bại!');
      }
    });
  }
}
