import { Component } from '@angular/core';
import { Level } from '../../core/models/level.model';
import { LevelService } from '../../core/services/level.service';
import { Footer } from '../../components/footer/footer';
import { Header } from '../../components/header/header';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { PaymentService } from '../../core/services/payment.service';

@Component({
  selector: 'app-courseview-level',
  imports: [Header, Footer, CommonModule],
  templateUrl: './courseview-level.html',
  styleUrl: './courseview-level.css',
})
export class CourseviewLevel {
  levels: Level[] = [];
  isLoading = true;

  constructor(
    private levelService: LevelService,
    private router: Router,
    private paymentService: PaymentService
  ) {}

  ngOnInit(): void {
    this.loadLevels();
  }

  // ===================== LOAD LEVELS (ĐÃ SỬA) =====================
  loadLevels() {
    this.levelService.getAll().subscribe({
      next: (data) => {
        this.levels = data.sort((a, b) => a.sort_Order - b.sort_Order);
        this.isLoading = false;

        // ⬇️ GỌI API CHECK PURCHASED CHO TỪNG LEVEL
        this.levels.forEach((level) => {
          this.checkPurchased(level);
        });
      },
      error: (err) => {
        console.error(err);
        this.isLoading = false;
      },
    });
  }

  // ===================== GO TO LESSON PAGE =====================
  goLessonPage(levelId?: number) {
    if (levelId) {
      this.router.navigate(['/users/lessonpage'], {
        queryParams: { levelId: levelId },
      });
    } else {
      this.router.navigate(['/users/lessonpage']);
    }
  }

  // ===================== LẤY USER ID TỪ LOCALSTORAGE =====================
  private getUserId(): number {
    const userJson = localStorage.getItem('currentUser');
    if (!userJson) return 0;

    try {
      const user = JSON.parse(userJson);
      return user?.id ?? 0;
    } catch {
      return 0;
    }
  }

  // ===================== KIỂM TRA ĐÃ MUA CHƯA =====================
  checkPurchased(level: any) {
    const userId = this.getUserId();

    if (!userId) {
      level.purchased = false;
      return;
    }

    this.paymentService.checkPurchased(userId, level.id).subscribe({
      next: (res) => {
        console.log('API purchased:', res);
        level.purchased = res.purchased;
      },
      error: (err) => {
        console.error('CHECK ERROR:', err);
        level.purchased = false;
      },
    });
  }
  handleClick(level: any) {
  if (level.purchased) {
    this.goLessonPage(level.id);
  } else {
    this.buyLevel(level);
  }
}


  // ===================== MUA LEVEL =====================
  buyLevel(level: any) {
    const userId = this.getUserId();

    if (!userId) {
      alert('Bạn cần đăng nhập!');
      return;
    }

    this.paymentService.createPayment(userId, level.id).subscribe((res) => {
      window.location.href = res.paymentUrl;
    });
  }
}
