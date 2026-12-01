import { Injectable, NgZone } from '@angular/core';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class IdleService {
  private timeoutMinutes = 10; // set thời gian tại đây
  private timeoutId: any;

  constructor(private auth: AuthService, private zone: NgZone) {}

  startWatching(): void {
    this.resetTimer();

    window.addEventListener('mousemove', () => this.resetTimer());
    window.addEventListener('keydown', () => this.resetTimer());
    window.addEventListener('click', () => this.resetTimer());
    window.addEventListener('scroll', () => this.resetTimer());
  }

  private resetTimer(): void {
    clearTimeout(this.timeoutId);

    this.zone.runOutsideAngular(() => {
      this.timeoutId = setTimeout(() => {
        this.zone.run(() => {
          this.auth.logout();
          alert('Phiên đăng nhập đã hết hạn do không hoạt động.');
        });
      }, this.timeoutMinutes * 1000);
    });
  }
}
