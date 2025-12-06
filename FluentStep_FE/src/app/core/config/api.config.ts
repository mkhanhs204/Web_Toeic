/**
 * API Configuration
 * Thay đổi baseUrl ở đây để cập nhật cho tất cả services
 */
export const API_CONFIG = {
  // Sử dụng HTTPS nếu backend chạy với HTTPS profile
   baseUrl: 'https://localhost:7170/api',
  
  // Hoặc sử dụng HTTP nếu backend chạy với HTTP profile
   //baseUrl: 'http://localhost:5275/api',
  
  // Timeout cho các requests (milliseconds)
  timeout: 30000
};

