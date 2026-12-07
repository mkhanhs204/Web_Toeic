/**
 * API Configuration
 * Thay đổi baseUrl ở đây để cập nhật cho tất cả services
 */
export const API_CONFIG = {
  // Sử dụng HTTPS nếu backend chạy với HTTPS profile
   baseUrl: 'http://localhost:5275/api',
  
  // Hoặc sử dụng HTTP nếu backend chạy với HTTP profile
   //baseUrl: 'http://localhost:5275/api',
  
  // Timeout cho các requests (milliseconds)
  timeout: 30000,

  // Google OAuth 2.0 Client ID (khớp với GoogleAuth__ClientId bên Backend)
  googleClientId: '875682580771-jfv66dnfhtnaif7oqqgn4abcudljuns9.apps.googleusercontent.com'
};

