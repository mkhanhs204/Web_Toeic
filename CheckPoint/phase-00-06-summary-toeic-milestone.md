# Checkpoint Tổng Hợp — Hoàn thành 6 Phase Kiến trúc TOEIC (Milestone 1)

> **Dự án:** `Web_Toeic` (**FluentStep**) — Nền tảng tự học & luyện thi TOEIC chuẩn quy trình doanh nghiệp  
> **Trạng thái:** Hoàn thành toàn bộ **6/6 Phase** | **30/30 Tests Pass** (25 Unit + 5 Integration) | **Docker Full-Stack Running** (`sqlserver`, `redis`, `backend`, `frontend`)  
> **Ngày tổng hợp:** 2026-12-03

---

## 1. Bức tranh tổng thể: Trước và Sau khi tái cấu trúc

| Tiêu chí | Trước đây (Codebase cũ) | Sau 6 Phase (Hiện tại) |
|---|---|---|
| **Kiến trúc Backend** | 4 project (`FluentStep.Shared` trống), Controller inject trực tiếp `FsaDbContext`, trả thẳng Entity (lộ `Password_Hash`), N+1 query | Chuẩn **3-Tier + 6 project** (`Shared`, `DAL`, `BLL`, `API`, `UnitTests`, `IntegrationTests`), `IUnitOfWork` + Specialized Repositories + Manual Mappers |
| **Xử lý lỗi & Validate** | `try/catch` thủ công rải rác ở Controller, 2 hàm regex tĩnh (`Validator.cs`) | **GlobalExceptionMiddleware** + `AppException` + `ApiResponse<T>` thống nhất + **FluentValidation** tự động qua `ValidationFilter` |
| **Auth & Bảo mật** | Thiếu `app.UseAuthentication()`, lệch section `Jwt`/`JwtSettings` dùng secret hardcode, mật khẩu commit trong `appsettings.json` | Đọc từ `.env`, `IOptions<JwtOptions>` Fail-Fast, **JWT + Refresh Token Rotation** (SHA-256 trên Redis) + **Google OAuth 2.0** (`Google.Apis.Auth`) |
| **Database (`FSA_DB06`)** | 16 bảng còn dính `Payment`/`Order`/`CardPayment`, thiếu Index, xóa cứng | **14 bảng** chuẩn flow Prep.vn (`QuestionGroups`, `LessonVocabularies`, `UserLevels`...), **Soft Delete** + Global Query Filter + **25 SQL Indexes** |
| **Caching & Hiệu năng** | Chưa có Redis, `TestService` bị N+1 query | **Redis 7** (`StackExchange.Redis`), **Cache-Aside + Cache Invalidation**, `.AsNoTracking()`, `.AsSplitQuery()`, `GROUP BY` gộp query |
| **Kiểm thử & CI/CD** | Không có test, không có CI | **25 Unit Tests** (xUnit + Moq) + **5 Integration Tests** (`WebApplicationFactory`) + **GitHub Actions CI** (`.github/workflows/ci.yml`) |
| **Frontend Angular 20** | Còn màn hình VNPay/Payment, hardcode URL API ở 11 service, `/users` thiếu guard | Đã xóa Payment, dùng `API_CONFIG.baseUrl`, gắn `authGuard`, `authInterceptor` unwrap `ApiResponse<T>` + auto refresh token (`shareReplay(1)`), có Google Sign-In |

---

## 2. Tổng hợp chi tiết 6 Phase đã thực hiện

| Phase | Mục tiêu chính | Thành quả nổi bật | Tài liệu chi tiết |
| :---: | :--- | :--- | :--- |
| **Phase 1** | Hạ tầng Docker + Redis, Quản lý Secrets & Dọn dẹp | Thêm **Redis 7** (`redis_data`, healthcheck) vào `docker-compose.yml`; tạo `.gitignore`, `.env.example`, `.env`; xóa Payment/VNPay (`PaymentController`, `VnPayLibrary`, `payment.service.ts`, `card-payment`, `payment-success`); sửa tên 8 file thừa dấu cách | [phase-01-infra-docker-redis-cleanup.md](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/CheckPoint/phase-01-infra-docker-redis-cleanup.md) |
| **Phase 2** | Nền móng Backend (`Shared`, Middleware, Options, Validation) | Xây `FluentStep.Shared` (`ApiResponse<T>`, `PagedResult<T>`, `AppException`, `Roles`, `CacheKeys`, `LearningEnums`); viết `GlobalExceptionMiddleware` + `ValidationFilter`; tách `Extensions/`; sửa `app.UseAuthentication()` & `JwtOptions` (`ValidateOnStart`); thêm Authorize Bearer trên Swagger | [phase-02-backend-core-foundation.md](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/CheckPoint/phase-02-backend-core-foundation.md) |
| **Phase 3** | Repository Pattern, Unit of Work & Đồng bộ API/FE | Xây `IUnitOfWork` + 8 Repositories chuyên biệt; viết Response DTOs & 7 Manual Mappers; refactor toàn bộ 11 Services & 11 Controllers (xóa sạch `FsaDbContext` khỏi Controller/BLL); sửa N+1 query bằng `GROUP BY`; đồng bộ `authInterceptor` unwrap `ApiResponse<T>` & `authGuard` | [phase-03-repository-uow-layer.md](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/CheckPoint/phase-03-repository-uow-layer.md) |
| **Phase 4** | Database TOEIC kiểu Prep, Soft Delete & SQL Indexes | Chuẩn hóa 14 bảng (`QuestionGroups`, `LessonVocabularies`, `UserLevels`, `UserSectionProgresses`...); tách 14 `IEntityTypeConfiguration<T>`; cài Soft Delete + Global Query Filter; đánh **25 SQL Index** (Filtered, Covering `INCLUDE`); chấm điểm TOEIC thang 5–495; chạy Migration `RebuildToeicPrepSchema` bảo toàn 100% dữ liệu & đo `SET SHOWPLAN_TEXT ON` | [phase-04-database-toeic-prep-schema.md](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/CheckPoint/phase-04-database-toeic-prep-schema.md) |
| **Phase 5** | Google Login OAuth 2.0, Refresh Token Rotation & Redis Cache | Tích hợp `StackExchange.Redis` qua `ICacheService`/`RedisCacheService`; triển khai **Refresh Token Rotation** & Logout revocation (`rt:{sha256}`); tích hợp **Google Login** (`Google.Apis.Auth`); áp dụng **Cache-Aside + Cache Invalidation** (`courses:*`, `levels:*`, `tests:*`); cập nhật Angular Google Sign-In + auto refresh 401 (`shareReplay(1)`) | [phase-05-auth-google-redis-caching.md](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/CheckPoint/phase-05-auth-google-redis-caching.md) |
| **Phase 6** | Unit Tests, Integration Tests, GitHub Actions CI & SQL Init | Tạo `FluentStep.UnitTests` (**25 tests** với xUnit + Moq) & `FluentStep.IntegrationTests` (**5 tests** với `WebApplicationFactory<Program>`); phát hiện & sửa bug `TimeSpan.TryParse("95")` ở `ProgressUpdateDto`; tạo `.github/workflows/ci.yml` (BE test + FE build + Docker check); đồng bộ `database/FSA_DB06_init.sql` | [phase-06-xunit-integration-and-ci.md](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/CheckPoint/phase-06-xunit-integration-and-ci.md) |

---

## 3. Sơ đồ kiến trúc hệ thống hiện tại

```mermaid
flowchart LR
    FE["Angular 20 SPA<br/>(Nginx :4200)<br/>AuthInterceptor + Google Sign-In"] -->|REST JSON + Bearer JWT| MW["Pipeline Middleware<br/>GlobalException -> CORS -> AuthN -> AuthZ"]
    MW --> CTRL["11 Thin Controllers<br/>ValidationFilter + ApiResponse"]
    CTRL --> BLL["FluentStep.BLL<br/>Services + FluentValidation + Mappers"]
    BLL --> UOW["FluentStep.DAL<br/>IUnitOfWork + 10 Repositories<br/>14 Entity Configurations + SoftDelete"]
    BLL --> REDIS_SVC["RedisCacheService<br/>Cache-Aside & Refresh Tokens"]
    UOW --> SQL[("SQL Server 2022 :1433<br/>FSA_DB06 + 25 Indexes")]
    REDIS_SVC --> REDIS[("Redis 7 :6379<br/>rt:* & cache keys")]
```

---

## 4. Tổng hợp kiểm chứng kỹ thuật đã chạy thực tế

- **Docker Compose Full Stack:** 4 dịch vụ `web_toeic_sqlserver` (`:1433`), `web_toeic_redis` (`:6379`), `web_toeic_backend` (`:5275`) và `web_toeic_frontend` (`:4200`) đều build sạch và vận hành ổn định.
- **Database (`FSA_DB06`):** Migration `RebuildToeicPrepSchema` chạy thành công không mất dữ liệu cũ; xác nhận đủ 25 Index trong `sys.indexes` và `Index Seek` qua `SET SHOWPLAN_TEXT ON`; đồng bộ hoàn chỉnh tại [FSA_DB06_init.sql](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/database/FSA_DB06_init.sql).
- **Redis & Auth Runtime Verification:** Xác nhận thực tế key `rt:{sha256}` được tạo khi login, xoay vòng (rotate) khi `/api/auth/refresh`, chặn `401` khi dùng lại token cũ hoặc sau `/api/auth/logout`, và tạo key `courses:1:details` khi gọi `/api/course/1/details`.
- **Automated Testing (`dotnet test FluentStep.sln`):** **30/30 Passed** (`25` Unit Tests trong `1.6872s` + `5` Integration Tests trong `2.4846s`, `0 Failed`, `0 Skipped`).

---

## 5. Bộ câu hỏi & từ khóa trọng tâm mang đi phỏng vấn Fresher (.NET)

1. **ASP.NET Core Pipeline & DI:** Giải thích được thứ tự `GlobalExceptionMiddleware -> CORS -> UseAuthentication -> UseAuthorization`, vòng đời `Singleton / Scoped / Transient`, lỗi **Captive Dependency**, và **Options Pattern** (`ValidateOnStart()`).
2. **Database & SQL Performance:** Giải thích được **N+1 Query** và cách xử lý (`Include`, `AsSplitQuery`, `GROUP BY` projection), **Soft Delete + Global Query Filter**, cách thiết kế **Filtered Unique Index** (`WHERE IsDeleted = 0`), **Covering Index (`INCLUDE`)**, và lý do **Cost-Based Optimizer** chọn `Clustered Index Scan` cho bảng nhỏ.
3. **Redis & Security:** Giải thích được **Cache-Aside + Cache Invalidation**, tại sao phải kết hợp **JWT ngắn hạn + Refresh Token Rotation (hash SHA-256) trên Redis**, và cơ chế **Google OAuth 2.0 ID Token Verification** phía Backend (kết hợp `shareReplay(1)` ở Frontend để xử lý nhiều `401` đồng thời).
4. **Testing & CI/CD:** Giải thích được **Testing Pyramid**, mẫu **AAA**, lý do cần **DIP (`IUnitOfWork`, `ICacheService`)** để mock với Moq, vai trò `WebApplicationFactory<Program>` trong Integration Test, và pipeline **GitHub Actions CI** + **Docker multi-stage build**.

---

## 6. Bước tiếp theo (Mốc mở rộng)

- **Kiểm tra & Commit local:** Review code trên local và commit milestone TOEIC hoàn chỉnh vào `main`.
- **Giai đoạn 2 — Mở rộng IELTS:** Mở rộng cấu trúc bài học/đề thi trên nền tảng hiện có (`ExamType.Ielts`, `SkillType`, Writing/Speaking rubric & submission) với kiến trúc 3-Tier, Redis và bộ Test CI sẵn có.
