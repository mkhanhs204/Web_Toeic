import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { AuthService, RegisterRequest } from '../../../../core/services/auth.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-adduser',
  imports: [FormsModule,RouterModule,CommonModule],
  templateUrl: './adduser.html',
  styleUrls: ['./adduser.css']
})
export class Adduser {
  fullName = '';
  email = '';
  password = '';

  successMessage = '';
  errorMessage = '';

  constructor(private authService: AuthService, private router: Router) {}

  onSubmit(): void {
  if (!this.fullName || !this.email || !this.password) {
    this.errorMessage = "Không được để trống các trường!";
    this.successMessage = "";
    return;
  }

  const request: RegisterRequest = {
    Full_Name: this.fullName,
    Email: this.email,
    Password: this.password
  };

  this.authService.register(request).subscribe({
    next: () => {
      this.successMessage = 'User được tạo thành công!';
      this.errorMessage = '';
      setTimeout(() => this.router.navigate(['/admin/users']), 1500);
    },
    error: err => {
      this.errorMessage = err.error?.message || 'Tạo User thất bại!';
      this.successMessage = '';
    }
  });
}
}
