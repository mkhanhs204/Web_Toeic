import { Component } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { LevelService } from '../../../../core/services/level.service';
import { Level } from '../../../../core/models/level.model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-addlevel',
  imports:[FormsModule, CommonModule],
  templateUrl: './addlevel.html',
  styleUrls: ['./addlevel.css']
})
export class Addlevel {

  title: string = '';
  description: string = '';
  difficulty!: number;
  price!: number;
  sortOrder!: number;
  courseId!: number;
  successMessage: string = '';
  errorMessage: string = '';
  is_Active = 1;

  constructor(private levelService: LevelService, private router: Router) { }

  onSubmit(): void {
  // Validate các trường string
  if (!this.title || !this.description || !this.courseId) {
    this.errorMessage = "Không được để trống các trường!";
    this.successMessage = "";
    return;
  }

  // Validate các trường number >0
  if (this.difficulty <= 0 || this.price <= 0 || this.sortOrder <= 0 || this.courseId <= 0) {
    this.errorMessage = "Các giá trị số phải lớn hơn 0!";
    this.successMessage = "";
    return;
  }

  // Check difficulty từ 1 đến 3
  if (this.difficulty < 1 || this.difficulty > 5) {
    this.errorMessage = "Difficulty phải từ 1 đến 5!";
    this.successMessage = "";
    return;
  }

  const newLevel = {
    title: this.title,
    description: this.description,
    difficulty: this.difficulty,
    price: this.price,
    sort_Order: this.sortOrder,
    course_Id: this.courseId,
    is_Active: true
  };

  this.levelService.create(newLevel).subscribe({
    next: () => {
      this.successMessage = "Level được tạo thành công!";
      this.errorMessage = "";
      setTimeout(() => this.router.navigate(['/admin/levels']), 1500);
    },
    error: err => {
      this.errorMessage = err.error?.message || "Tạo Level thất bại!";
      this.successMessage = "";
    }
  });
}

}
