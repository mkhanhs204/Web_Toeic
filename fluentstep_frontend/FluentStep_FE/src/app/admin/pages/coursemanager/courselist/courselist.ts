import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Course } from '../../../../core/models/course.model';
import { CourseService } from '../../../../core/services/course.service';
import { Level } from '../../../../core/models/level.model';
import { LevelService } from '../../../../core/services/level.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-courselist',
  imports: [CommonModule, FormsModule],
  templateUrl: './courselist.html',
  styleUrl: './courselist.css',
})
export class Courselist {
  courses: Course[] = [];
  courseLevels: { [courseId: number]: Level[] } = {};
  loading = false;
  error: string | null = null;

  // edit inline
  editingCourseId: number | null = null;
  selectedLevels: Level[] = [];

  constructor(
    private courseService: CourseService,
    private levelService: LevelService
  ) {}

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses() {
  this.loading = true;

  this.courseService.getAll().subscribe({
    next: (courses) => {
      this.courses = courses;

      courses.forEach((course) => {
        this.levelService.getByCourse(course.id).subscribe({
          next: (levels) => {           
           this.courseLevels[course.id] = levels.filter(l => l.is_Active === true);
          },
          error: () => console.error('Không tải được level')
        });
      });

      this.loading = false;
    },
    error: () => {
      this.error = 'Không thể tải Courses';
      this.loading = false;
    },
  });
}


  toggleEdit(course: Course) {
    if (this.editingCourseId === course.id) {
      this.editingCourseId = null;
    } else {
      this.editingCourseId = course.id;
      this.selectedLevels = [...(this.courseLevels[course.id] || [])];
    }
  }

  removeLevel(level: Level) {
  if (level.sort_Order <= 3) return;
  this.selectedLevels = this.selectedLevels.filter(l => l.id !== level.id);
}



  saveChangesInline(course: Course) {
  if (!confirm('Bạn có chắc muốn lưu các thay đổi này không?')) return;

  // Xác định các level đã bị xóa
  const originalLevels = this.courseLevels[course.id] || [];
  const deletedLevels = originalLevels.filter(
    l => !this.selectedLevels.find(sl => sl.id === l.id)
  );

  // Xóa trên server các level bị xóa
  deletedLevels.forEach(level => {
    this.levelService.delete(level.id!).subscribe({
      next: () => console.log(`Deleted level ${level.id}`),
      error: () => alert(`Xóa level ${level.title} thất bại!`)
    });
  });

  // Cập nhật course
  this.courseService.update(course.id, course).subscribe({
    next: () => {
      this.courseLevels[course.id] = [...this.selectedLevels];
      this.editingCourseId = null;
      this.loadCourses();
    },
    error: () => alert('Cập nhật course thất bại!')
  });
}
}
