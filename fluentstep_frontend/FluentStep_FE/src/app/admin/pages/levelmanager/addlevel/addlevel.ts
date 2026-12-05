import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { LevelService } from '../../../../core/services/level.service';
import { Level } from '../../../../core/models/level.model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-addlevel',
  imports: [FormsModule, CommonModule, RouterModule],
  templateUrl: './addlevel.html',
  styleUrls: ['./addlevel.css']
})
export class Addlevel {
  title: string = '';
  description: string = '';
  difficulty: number = 1;
  targetScore: number = 450;
  sortOrder: number = 1;
  courseId: number = 1;
  successMessage: string = '';
  errorMessage: string = '';

  constructor(private levelService: LevelService, private router: Router) {}

  onSubmit(): void {
    if (!this.title.trim() || !this.description.trim() || !this.courseId) {
      this.errorMessage = 'Không được để trống các trường!';
      this.successMessage = '';
      return;
    }

    if (this.difficulty < 1 || this.difficulty > 5) {
      this.errorMessage = 'Difficulty phải từ 1 đến 5!';
      this.successMessage = '';
      return;
    }

    if (this.targetScore < 0 || this.sortOrder <= 0 || this.courseId <= 0) {
      this.errorMessage = 'Course ID, Sort Order phải > 0 và Target Score >= 0!';
      this.successMessage = '';
      return;
    }

    const newLevel: Level = {
      title: this.title.trim(),
      description: this.description.trim(),
      difficulty: this.difficulty,
      targetScore: this.targetScore,
      sort_Order: this.sortOrder,
      course_Id: this.courseId,
      is_Active: true
    };

    this.levelService.create(newLevel).subscribe({
      next: () => {
        this.successMessage = 'Level được tạo thành công!';
        this.errorMessage = '';
        setTimeout(() => this.router.navigate(['/admin/levels']), 1200);
      },
      error: err => {
        this.errorMessage = err.error?.message || 'Tạo Level thất bại!';
        this.successMessage = '';
      }
    });
  }
}
