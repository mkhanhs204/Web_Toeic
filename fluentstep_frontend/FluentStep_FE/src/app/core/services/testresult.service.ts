import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TestResultDTO } from '../models/test-result.model'; // Đảm bảo đường dẫn chính xác
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class TestResultService {

  private apiUrl = `${API_CONFIG.baseUrl}/testresults`;  // API URL, thay thế cho đúng

  constructor(private http: HttpClient) { }

  // Gửi kết quả bài kiểm tra đến API
  submitTestResult(testResultDTO: TestResultDTO): Observable<{ message: string; testResultId: number }> {
    return this.http.post<{ message: string; testResultId: number }>(`${this.apiUrl}/submit-test-result`, testResultDTO);
  }

  getById(testResultId: number): Observable<TestResultDTO> {
    return this.http.get<TestResultDTO>(`${this.apiUrl}/${testResultId}`);
  }

  getResultByTestId(testId: number): Observable<TestResultDTO> {
    return this.http.get<TestResultDTO>(`${this.apiUrl}/by-test/${testId}`);
  }

  getByUserAndTest(userId: number, testId: number): Observable<TestResultDTO> {
  return this.http.get<TestResultDTO>(
    `${this.apiUrl}/by-user-and-test`,
    { params: { userId, testId } }
  );
}

  updateTestResult(payload: TestResultDTO): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/update-test-result`, payload);
  }
}
