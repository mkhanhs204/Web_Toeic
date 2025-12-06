import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';

// HEADER + FOOTER
import { Header } from '../../components/header/header';
import { Footer } from '../../components/footer/footer';

@Component({
  selector: 'app-card-payment',
  standalone: true,
  imports: [CommonModule, FormsModule, Header, Footer],
  templateUrl: './card-payment.html',
  styleUrl: './card-payment.css',
})
export class CardPaymentComponent {

  levelId!: number;
  loading = false;

  model = {
    cardNumber: '',
    cardName: '',
    expireDate: '',
    cvv: '',
    otp: '',
    amount: 0
  };

  constructor(
    private route: ActivatedRoute,
    private http: HttpClient,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.levelId = Number(this.route.snapshot.queryParamMap.get('levelId'));
  }

  submitPayment() {
    this.loading = true;

    const userId = Number(localStorage.getItem("userId"));

    const payload = {
      userId,
      levelId: this.levelId,
      ...this.model
    };

    this.http.post<any>("https://localhost:7170/api/payment/card", payload)
      .subscribe({
        next: res => {
          this.loading = false;

          if (res?.paymentUrl) {
            window.location.href = res.paymentUrl;
          } else {
            alert("Thanh toán thất bại (không có URL VNPay)");
          }
        },
        error: err => {
          this.loading = false;
          console.error(err);
          alert("Lỗi server khi thanh toán");
        }
      });
  }

}
