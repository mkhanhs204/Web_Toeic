import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Header } from '../../components/header/header';
import { Footer } from '../../components/footer/footer';
import { AuthService } from '../../core/services/auth.service';
import { ProfileService, UserProfile } from '../../core/services/profile.service';
import { MediaService } from '../../core/services/media.service';

@Component({
  standalone: true,
  selector: 'app-profile',
  imports: [CommonModule, FormsModule, RouterModule, Header, Footer],
  templateUrl: './profile.component.html'
})
export class ProfileComponent implements OnInit {
  profile: UserProfile | null = null;
  isLoading = true;

  // Profile form fields
  fullName = '';
  avatarUrl = '';
  targetScore: number | null = null;
  isSavingProfile = false;
  isUploadingAvatar = false;
  profileSuccess = '';
  profileError = '';

  // Password form fields
  currentPassword = '';
  newPassword = '';
  confirmPassword = '';
  isChangingPassword = false;
  passwordSuccess = '';
  passwordError = '';

  constructor(
    private profileService: ProfileService,
    private authService: AuthService,
    public mediaService: MediaService
  ) {}

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.isLoading = true;
    this.profileError = '';

    this.profileService.getMyProfile().subscribe({
      next: (data) => {
        this.profile = data;
        this.fullName = data.full_Name || '';
        this.avatarUrl = data.avatarUrl || '';
        this.targetScore = data.targetScore ?? null;
        this.isLoading = false;
      },
      error: (err) => {
        this.profileError = err?.error?.message || 'Không thể tải thông tin hồ sơ.';
        this.isLoading = false;
      }
    });
  }

  get displayAvatarUrl(): string {
    return this.mediaService.toDirectMediaUrl(this.avatarUrl);
  }

  onAvatarSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.isUploadingAvatar = true;
    this.profileError = '';
    this.profileSuccess = '';

    this.profileService.uploadAvatar(file).subscribe({
      next: (res) => {
        this.avatarUrl = res.relativePath || res.url;
        this.isUploadingAvatar = false;
        this.profileSuccess = 'Đã tải ảnh lên. Nhấn "Lưu thay đổi" để cập nhật hồ sơ.';
        input.value = '';
      },
      error: (err) => {
        this.profileError = err?.error?.message || 'Tải ảnh đại diện thất bại.';
        this.isUploadingAvatar = false;
        input.value = '';
      }
    });
  }

  saveProfile(): void {
    this.profileError = '';
    this.profileSuccess = '';

    if (!this.fullName.trim()) {
      this.profileError = 'Họ tên không được để trống.';
      return;
    }

    if (this.targetScore !== null && (this.targetScore < 10 || this.targetScore > 990)) {
      this.profileError = 'Mục tiêu điểm TOEIC phải nằm trong khoảng 10 đến 990.';
      return;
    }

    this.isSavingProfile = true;
    this.profileService
      .updateMyProfile({
        full_Name: this.fullName.trim(),
        avatarUrl: this.avatarUrl.trim() || null,
        targetScore: this.targetScore
      })
      .subscribe({
        next: (updated) => {
          this.profile = updated;
          this.fullName = updated.full_Name;
          this.avatarUrl = updated.avatarUrl || '';
          this.targetScore = updated.targetScore ?? null;
          this.authService.updateCurrentUserProfile(updated.full_Name, updated.avatarUrl);
          this.isSavingProfile = false;
          this.profileSuccess = 'Cập nhật hồ sơ thành công!';
        },
        error: (err) => {
          this.profileError =
            err?.error?.errors?.[0] || err?.error?.message || 'Cập nhật hồ sơ thất bại.';
          this.isSavingProfile = false;
        }
      });
  }

  changePassword(): void {
    this.passwordError = '';
    this.passwordSuccess = '';

    if (this.profile?.hasPassword && !this.currentPassword) {
      this.passwordError = 'Vui lòng nhập mật khẩu hiện tại.';
      return;
    }

    if (this.newPassword.length < 6) {
      this.passwordError = 'Mật khẩu mới phải có ít nhất 6 ký tự.';
      return;
    }

    if (this.newPassword !== this.confirmPassword) {
      this.passwordError = 'Mật khẩu xác nhận không khớp.';
      return;
    }

    this.isChangingPassword = true;
    this.profileService
      .changePassword({
        currentPassword: this.profile?.hasPassword ? this.currentPassword : null,
        newPassword: this.newPassword,
        confirmPassword: this.confirmPassword
      })
      .subscribe({
        next: () => {
          this.isChangingPassword = false;
          this.passwordSuccess = 'Đổi mật khẩu thành công!';
          this.currentPassword = '';
          this.newPassword = '';
          this.confirmPassword = '';
          if (this.profile) {
            this.profile = { ...this.profile, hasPassword: true };
          }
        },
        error: (err) => {
          this.passwordError =
            err?.error?.errors?.[0] || err?.error?.message || 'Đổi mật khẩu thất bại.';
          this.isChangingPassword = false;
        }
      });
  }
}
