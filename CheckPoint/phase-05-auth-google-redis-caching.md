# Checkpoint Phase 5 — Google Login (OAuth 2.0), Refresh Token Rotation & Redis Caching

> **Trạng thái:** Hoàn thành, build sạch cả Backend (`.NET 8`) & Frontend (`Angular 20`) trên Docker, đã kiểm chứng trực tiếp Redis keys (`rt:*`, `courses:1:details`), Refresh Token Rotation, Logout Revocation và endpoint Google Auth.  
> **Ngày thực hiện:** 2026-12-03

---

## 1. Tóm tắt những việc đã làm

1. **Tích hợp Redis (`StackExchange.Redis`) vào DAL & DI Container:**
   - Thêm package `StackExchange.Redis` (`2.8.16`) vào `FluentStep.DAL`.
   - Thiết kế interface [ICacheService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Caching/ICacheService.cs) và cài đặt [RedisCacheService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Caching/RedisCacheService.cs) dùng `IConnectionMultiplexer` (`Singleton`, `AbortOnConnectFail = false`), serialize JSON theo `CamelCase`, và tự động fallback log warning nếu Redis gặp sự cố mạng trên thao tác đọc/ghi cache.
   - Chuẩn hóa bộ khóa cache tại [CacheKeys.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Constants/CacheKeys.cs) (`courses:all`, `courses:first:details`, `courses:{id}:details`, `levels:all`, `levels:course:{id}`, `tests:all`, `tests:{id}:toeic`, `rt:{tokenHash}`).

2. **Refresh Token Rotation & Thu hồi phiên (Revocation) trên Redis:**
   - Bổ sung `RefreshTokenExpirationDays` (mặc định 7 ngày, Validate `1–90`) vào [JwtOptions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Options/JwtOptions.cs).
   - Cập nhật [AuthService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/AuthService.cs):
     - Sinh **Refresh Token** ngẫu nhiên 64 bytes (`RandomNumberGenerator.GetBytes`), mã hóa **SHA-256** trước khi lưu key `rt:{tokenHash} -> userId` vào Redis với TTL tương ứng.
     - Cơ chế **Refresh Token Rotation**: khi gọi `POST /api/auth/refresh`, hệ thống xóa ngay key `rt:{oldHash}` cũ trước khi cấp cặp Access Token + Refresh Token mới — token cũ nếu bị đánh cắp và dùng lại sẽ bị từ chối `401`.
     - Cơ chế **Logout Revocation**: `POST /api/auth/logout` xóa ngay key `rt:{tokenHash}` khỏi Redis.

3. **Google Login (OAuth 2.0 ID Token Verification):**
   - Thêm package `Google.Apis.Auth` (`1.68.0`) vào `FluentStep.BLL`.
   - Tạo [IGoogleTokenVerifier.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/IService/IGoogleTokenVerifier.cs) & [GoogleTokenVerifier.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/GoogleTokenVerifier.cs) xác thực `IdToken` từ Google Identity Services bằng `GoogleJsonWebSignature.ValidateAsync` đối chiếu `Audience = GoogleAuthOptions.ClientId`.
   - Tạo endpoint `POST /api/auth/google` trong [AuthController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/AuthController.cs), hỗ trợ cả tạo tài khoản mới (`AuthProvider = "Google"`) lẫn liên kết `GoogleId` + `AvatarUrl` với tài khoản trùng email sẵn có.

4. **Áp dụng Cache-Aside & Cache Invalidation trong BLL:**
   - **Cache-Aside (Read):** [CourseService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/CourseService.cs) (TTL 15 phút), [LevelService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/LevelService.cs), [TestService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/TestService.cs).
   - **Cache Invalidation (Write/Delete):** Tự động xóa cache theo prefix (`courses:*`, `levels:*`, `tests:*`) khi Admin tạo/sửa/xóa ở `CourseService`, `LevelService`, `LessonService`, `SectionService`, `LessonBundleService`, và `TestService`.

5. **Cập nhật Angular 20 Frontend:**
   - Tải Google Identity Services SDK trong [index.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/index.html) và bổ sung `googleClientId` vào [api.config.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/config/api.config.ts).
   - Cập nhật [auth.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/auth.service.ts): lưu `refresh_token`, thêm `loginWithGoogle()`, `refreshToken()` (dùng `shareReplay(1)` để gộp nhiều request 401 đồng thời thành 1 lần gọi `/refresh` duy nhất, tránh xung đột Refresh Token Rotation), và gọi `POST /auth/logout` thu hồi token.
   - Cập nhật [auth.interceptor.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/interceptors/auth.interceptor.ts): tự động refresh khi nhận `401` (bỏ qua `/auth/*` để tránh vòng lặp vô hạn) và unwrap chuẩn `ApiResponse<T>`.
   - Bổ sung nút Google Sign-In trong [login.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/login/login.ts) và [login.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/login/login.html).

---

## 2. Danh sách file đã tạo mới & chỉnh sửa

### File tạo mới
- `fluentstep_backend/FluentStep.DAL/Caching/ICacheService.cs`
- `fluentstep_backend/FluentStep.DAL/Caching/RedisCacheService.cs`
- `fluentstep_backend/FluentStep.BLL/IService/IGoogleTokenVerifier.cs`
- `fluentstep_backend/FluentStep.BLL/Service/GoogleTokenVerifier.cs`

### File chỉnh sửa
- **Backend Infrastructure & Config:**
  - [FluentStep.DAL.csproj](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/FluentStep.DAL.csproj) (`StackExchange.Redis` `2.8.16`)
  - [FluentStep.BLL.csproj](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/FluentStep.BLL.csproj) (`Google.Apis.Auth` `1.68.0`)
  - [CacheKeys.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Constants/CacheKeys.cs)
  - [ServiceCollectionExtensions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Extensions/ServiceCollectionExtensions.cs)
- **Backend Auth & Caching:**
  - [JwtOptions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Options/JwtOptions.cs)
  - [AuthRequest.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/AuthRequest.cs)
  - [AuthValidators.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Validators/AuthValidators.cs)
  - [IAuthService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/IService/IAuthService.cs), [AuthService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/AuthService.cs)
  - [AuthController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/AuthController.cs)
  - `CourseService.cs`, `LevelService.cs`, `LessonService.cs`, `SectionService.cs`, `LessonBundleService.cs`, `TestService.cs`
- **Frontend Angular 20:**
  - [index.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/index.html)
  - [api.config.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/config/api.config.ts)
  - [auth.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/auth.service.ts)
  - [auth.interceptor.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/interceptors/auth.interceptor.ts)
  - [login.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/login/login.ts), [login.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/login/login.html)

---

## 3. Kết quả kiểm chứng thực tế trên Docker

| Hạng mục kiểm chứng | Lệnh / Endpoint | Kết quả quan sát |
|---|---|---|
| Build Backend + Frontend | `docker compose up -d --build backend frontend` | Exit `0`, publish `.NET 8` & build `Angular 20` thành công, 4 container đều Running/Healthy |
| Login cấp Refresh Token | `POST /api/auth/login` | `success=True`, trả đủ `token` + `refreshToken`; Redis có key `rt:D3E12B62...` (SHA-256) |
| Refresh Token Rotation | `POST /api/auth/refresh` (lần 1) | `success=True`, cấp `refreshToken` mới khác token cũ (`rotated=True`) |
| Chặn dùng lại token cũ | `POST /api/auth/refresh` (dùng lại token cũ) | Trả `401` (`"Invalid or expired refresh token."`) |
| Logout thu hồi token | `POST /api/auth/logout` -> `/auth/refresh` | Logout `200`; gọi lại `/auth/refresh` trả `401` |
| Cache-Aside Course Details | `GET /api/course/1/details` | `success=True` (`"Khóa học Toeic"`); Redis tạo key `courses:1:details` |
| Google Auth error handling | `POST /api/auth/google` (khi chưa cấu hình `GOOGLE_CLIENT_ID`) | Trả `400` JSON `ApiResponse` sạch (`"Google OAuth ClientId is not configured on the server."`) |
| Frontend serving | `GET http://localhost:4200` | HTTP `200`, HTML chứa script `accounts.google.com/gsi/client` |

---

## 4. Kiến thức cốt lõi & Góc nhìn phỏng vấn Fresher

### 4.1. Vì sao dùng **Cache-Aside** cho khóa học/đề thi?
- **Cơ chế:** Khi đọc, Service hỏi Redis trước (**Cache Hit** thì trả luôn từ RAM, bỏ qua SQL Server). Nếu **Cache Miss**, mới query SQL Server rồi ghi kết quả vào Redis kèm **TTL** (10–15 phút). Khi Admin sửa/xóa dữ liệu, dùng **Cache Invalidation** xóa key cũ (`RemoveByPrefixAsync`) để tránh dữ liệu cũ (**stale data**).
- **Trade-off phỏng vấn:** Không dùng Write-Through vì dữ liệu khóa học có nhiều quan hệ lồng nhau (`Course -> Level -> Lesson -> Section`), ghi thẳng cache ở từng bảng con rất phức tạp và dễ sai lệch. Xóa cache khi ghi (Invalidate) đơn giản, an toàn và để request đọc kế tiếp tự nạp lại cache chuẩn.

### 4.2. Vì sao cần **Refresh Token Rotation** & chỉ lưu **SHA-256 Hash** trong Redis?
- **Vấn đề của JWT thuần:** JWT Access Token là stateless — một khi đã ký thì không thể thu hồi trước hạn nếu lộ. Vì vậy Access Token phải có hạn ngắn (ví dụ 15–60 phút), đi kèm Refresh Token dài hạn lưu trạng thái trên Redis để có thể **revoke khi Logout**.
- **Tại sao hash SHA-256 trước khi lưu Redis?** Giống nguyên tắc không lưu mật khẩu plaintext: nếu ai đó đọc trộm dữ liệu Redis (`KEYS *` / `GET`), họ chỉ thấy chuỗi hash SHA-256 chứ không dùng được để gọi `/api/auth/refresh`.
- **Refresh Token Rotation:** Mỗi Refresh Token chỉ dùng được **đúng 1 lần**. Ngay khi đổi lấy token mới, token cũ bị xóa ngay lập tức, giảm cửa sổ rủi ro nếu token bị đánh cắp.

### 4.3. Luồng **Google OAuth 2.0 ID Token Verification** hoạt động ra sao?
1. Người dùng bấm "Continue with Google" trên Frontend -> Google Identity Services popup trả về một `credential` (**JWT ID Token** do Google ký bằng Private Key của Google).
2. Frontend gửi `idToken` này lên `POST /api/auth/google`.
3. Backend dùng `Google.Apis.Auth` tải Public Key của Google, kiểm tra chữ ký, hạn token (`exp`), `iss`, và đặc biệt là `aud` phải khớp đúng `GoogleAuth:ClientId` của ứng dụng mình (chống giả mạo token từ app khác).
4. Xác thực xong, Backend tự tạo hoặc liên kết `User` trong SQL Server rồi cấp bộ **JWT + Refresh Token nội bộ** của hệ thống FluentStep.

### 4.4. Tại sao Frontend cần `shareReplay(1)` trong `AuthService.refreshToken()`?
- Khi một trang gọi cùng lúc 3 API (ví dụ `getCourseDetails`, `getUserProgress`, `getStats`) lúc Access Token vừa hết hạn, cả 3 đều trả `401`.
- Nếu `authInterceptor` gọi 3 request `/auth/refresh` song song với cùng 1 Refresh Token cũ, request thứ 1 sẽ **rotate (xóa)** token cũ trên Redis, khiến request thứ 2 và 3 bị `401` và đá người dùng logout oan!
- Dùng `refreshInFlight$` + `shareReplay(1)` + `finalize()` giúp 3 request `401` cùng chờ kết quả của **1 lần refresh duy nhất**, sau đó tất cả retry bằng Access Token mới.
