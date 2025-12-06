import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-payment-success',
  templateUrl: './payment-success.html'
})
export class PaymentSuccessComponent {

  status: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    this.status = this.route.snapshot.queryParamMap.get('status');

    if (this.status === 'success') {
      alert("Thanh toán thành công!");
      this.router.navigate(['/users/viewcourse/1']); // quay về trang chính
    } else {
      alert("Thanh toán thất bại!");
      this.router.navigate(['/users/viewcourse/1']);
    }
  }
}
