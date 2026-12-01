import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {

  private api = "https://localhost:7170/api/payment";

  constructor(private http: HttpClient) {}

  createPayment(userId: number, levelId: number) {
    const params = new HttpParams()
      .set("userId", userId)
      .set("levelId", levelId);

    return this.http.post<any>(`${this.api}/create-payment`, {}, { params });
  }

  checkPurchased(userId: number, levelId: number) {
    return this.http.get<any>(`${this.api}/check?userId=${userId}&levelId=${levelId}`);
  }
}
