import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { UserService } from '../../../../core/services/user.service';
import { User } from '../../../../core/models/user.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-userlist',
  templateUrl: './userlist.html',
  styleUrls: ['./userlist.css'], // ✅ fix styleUrls
  standalone: true,              // ✅ standalone component
  imports: [CommonModule, FormsModule, RouterOutlet] // ✅ chỉ khai báo imports nếu standalone
})
export class Userlist implements OnInit {
  users: User[] = [];

  constructor(private userService: UserService, private router: Router) { }
  errorMessage = '';

  //edit user
  isEditModalOpen = false;
  editingUser: User | null = null;
  editFullName = '';
  editEmail = '';
  editPassword = '';

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getAllUsers().subscribe({
      next: data => this.users = data,
      error: err => this.errorMessage = 'Load users failed'
    });
  }

  addUser(): void {
  this.router.navigate(['/admin/users/adduser']);
}

  deleteUser(id: number): void {
    if (!confirm('Bạn có chắc muốn xóa user này?')) return;

    this.userService.deleteUser(id).subscribe({
      next: () => {
        this.users = this.users.filter(u => u.id !== id);
      },
      error: err => {
        this.errorMessage = 'Delete user failed';
      }
    });
  }

  openEditModal(user: User): void {
  this.editingUser = { ...user }; // clone user để sửa
  this.editFullName = user.full_Name;
  this.editEmail = user.email;
  this.editPassword = ''; // password để trống
  this.isEditModalOpen = true;
}

closeEditModal(): void {
  this.isEditModalOpen = false;
  this.editingUser = null;
  this.errorMessage = '';
}

saveEdit(): void {
  if (!this.editingUser) return;

  if (!this.editFullName || !this.editEmail) {
    this.errorMessage = 'Full Name và Email không được để trống';
    return;
  }

  // Tạo object gửi lên backend đúng kiểu UserUpdate
  const updatedUser: any = {
    full_Name: this.editFullName,
    email: this.editEmail,
    password_Hash: this.editPassword?.trim() || '' // nếu để trống thì gửi string rỗng
  };

  this.userService.updateUser(this.editingUser.id, updatedUser).subscribe({
    next: (res) => {
      const index = this.users.findIndex(u => u.id === this.editingUser!.id);
      if (index !== -1) this.users[index] = res;
      this.closeEditModal();
    },
    error: (err) => {
      console.error(err);
      this.errorMessage = err?.error?.message || 'Update user failed';
    }
  });
}


}
