# Checkpoint Phase 6 — Unit Tests (xUnit + Moq), Integration Tests, GitHub Actions CI & Milestone SQL

> **Trạng thái:** Hoàn thành toàn bộ 6/6 Phase kiến trúc TOEIC. Tất cả 30/30 test (25 Unit Tests + 5 Integration Tests) pass 100%, Docker Backend image build sạch và sẵn sàng chuyển sang Giai đoạn 2 (**IELTS**).  
> **Ngày thực hiện:** 2026-12-03

---

## 1. Tóm tắt những việc đã làm

1. **Thiết lập `FluentStep.UnitTests` (xUnit + Moq — 25 tests):**
   - Khởi tạo project [FluentStep.UnitTests.csproj](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.UnitTests/FluentStep.UnitTests.csproj) tham chiếu `FluentStep.BLL`, `FluentStep.DAL`, `FluentStep.Shared` và gắn vào [FluentStep.sln](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.sln).
   - [AuthServiceTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.UnitTests/Services/AuthServiceTests.cs) (9 tests): kiểm thử `RegisterAsync` (BCrypt + lưu hash SHA-256 `rt:*` lên `ICacheService`), `ConflictException` khi trùng email, `LoginAsync` đúng/sai mật khẩu, `GoogleLoginAsync` (tạo mới hoặc link `GoogleId`), `RefreshTokenAsync` (Rotation xóa token cũ, chặn token hết hạn/thu hồi) và `LogoutAsync`.
   - [TestResultServiceTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.UnitTests/Services/TestResultServiceTests.cs) (4 tests): kiểm thử quy đổi điểm TOEIC Listening/Reading (thang 5–495, tổng 10–990), tự động mở khóa Level tiếp theo khi pass `LevelCheckpoint`, cho phép bỏ trống câu (`AnswerId = null`), và rollback transaction khi lỗi DB.
   - [UserProgressServiceTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.UnitTests/Services/UserProgressServiceTests.cs) (3 tests): kiểm thử ngưỡng tự hoàn thành `>= 80%`, parse `PlaybackPosition`, `NotFoundException`.
   - [CourseServiceTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.UnitTests/Services/CourseServiceTests.cs) (3 tests): kiểm thử Cache Hit (không gọi DB), Cache Miss (đọc DB + ghi Redis) và Cache Invalidation theo prefix `courses:`.
   - [AuthValidatorsTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.UnitTests/Validators/AuthValidatorsTests.cs) (6 test cases): kiểm thử FluentValidation cho `Register`, `Login`, `GoogleLogin` và `RefreshToken`.

2. **Phát hiện & sửa bug thực tế nhờ Unit Test (`ProgressUpdateDto`):**
   - Trong quá trình chạy test, `UserProgressServiceTests` phát hiện [ProgressUpdateDto.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/ProgressUpdateDto.cs) gọi `TimeSpan.TryParse("95")` trước `double.TryParse`, khiến `"95"` giây bị hiểu nhầm thành **95 ngày** (`8,208,000` giây)!
   - Đã sửa lại thứ tự kiểm tra (`!trimmed.Contains(':') && double.TryParse(...)`) trước khi parse `TimeSpan`.

3. **Thiết lập `FluentStep.IntegrationTests` (`WebApplicationFactory<Program>` — 5 tests):**
   - Tạo [CustomWebApplicationFactory.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.IntegrationTests/Infrastructure/CustomWebApplicationFactory.cs) chạy môi trường `"Testing"` (cập nhật [Program.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Program.cs) bỏ qua `Migrate()`/`SendData` khi là `"Testing"`): thay thế `FsaDbContext` bằng **EF Core InMemory**, `ICacheService` bằng `InMemoryTestCacheService` và `IGoogleTokenVerifier` bằng `FakeGoogleTokenVerifier`.
   - [AuthAndCourseEndpointsTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.IntegrationTests/Endpoints/AuthAndCourseEndpointsTests.cs) (5 tests): test HTTP end-to-end vòng đời `register -> refresh -> chặn dùng lại rt cũ (401) -> logout -> chặn sau logout (401)`, `POST /api/auth/google` (200 và 401), Validation Filter (400 trả danh sách lỗi chuẩn `ApiResponse`), và `GET /api/course/1/details` (200 vs 404).

4. **Thiết lập GitHub Actions CI & cập nhật Dockerfile:**
   - Tạo [.github/workflows/ci.yml](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/.github/workflows/ci.yml) với 3 job tự động khi `push` / `pull_request` vào `main`:
     1. `backend-test`: restore, build Release & `dotnet test FluentStep.sln`.
     2. `frontend-build`: `npm ci` & `npm run build` Angular 20.
     3. `docker-build-check`: kiểm tra build Docker image cho cả Backend & Frontend (`push: false`).
   - Tinh chỉnh [Dockerfile](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/Dockerfile) chạy `dotnet restore FluentStep/FluentStep.csproj` để build image production nhanh và không kéo theo package test vào stage runtime.

5. **Đồng bộ `database/FSA_DB06_init.sql` (Milestone TOEIC):**
   - Dùng `dotnet ef dbcontext script` xuất chính xác cấu trúc 14 bảng chuẩn hóa, khóa ngoại `ON DELETE NO ACTION`, lịch sử EF Migration (`20251205085746_IniticialCreate`, `20261203111413_RebuildToeicPrepSchema`) và toàn bộ 25 Non-Clustered / Unique / Filtered / Covering Index vào [FSA_DB06_init.sql](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/database/FSA_DB06_init.sql).

---

## 2. Kết quả chạy kiểm thử & build

| Hạng mục | Lệnh chạy | Kết quả |
|---|---|---|
| **Unit Tests** | `dotnet test FluentStep.sln --verbosity normal` *(container `dotnet/sdk:8.0`)* | **25/25 Passed**, 0 Failed, 0 Skipped (1.6872s) |
| **Integration Tests** | `dotnet test FluentStep.sln --verbosity normal` *(container `dotnet/sdk:8.0`)* | **5/5 Passed**, 0 Failed, 0 Skipped (2.4846s) |
| **Backend Docker Image** | `docker compose build backend` | Build & publish thành công (`0 Error(s)`) |

---

## 3. Kiến thức cốt lõi & Góc nhìn phỏng vấn Fresher

### 3.1. **Testing Pyramid** — Unit Test vs Integration Test khác gì nhau?
- **Unit Test (tầng đáy, số lượng nhiều, chạy cực nhanh):** Cô lập **1 hàm/1 Service** ở tầng BLL; mọi dependency bên ngoài (`IUnitOfWork`, `ICacheService`, `IGoogleTokenVerifier`) đều được giả lập bằng **Moq**. Không chạm DB hay Redis thật → phát hiện nhanh bug logic (như bug `TimeSpan.TryParse("95")` vừa gặp).
- **Integration Test (tầng giữa, số lượng vừa phải):** Kiểm thử **cả pipeline HTTP** từ Routing → Authentication → ValidationFilter → Controller → BLL → Repository → GlobalExceptionMiddleware thông qua `WebApplicationFactory<Program>` và `HttpClient`. Đảm bảo các mảnh ghép nối với nhau khớp hoàn toàn về status code (`400/401/404/200`) và JSON contract (`ApiResponse<T>`).

### 3.2. Mô hình **AAA (Arrange – Act – Assert)** & **DIP hỗ trợ Testability**
- Mỗi test chuẩn chia rõ 3 phần: **Arrange** (chuẩn bị input & mock setup), **Act** (gọi method `_sut`), **Assert** (kiểm tra kết quả trả về & `Verify` mock).
- Lý do ở Phase 3 ta tách `IUnitOfWork` + `ICacheService` + `IGoogleTokenVerifier`: tuân thủ **Dependency Inversion Principle (DIP)** — Service phụ thuộc interface chứ không phụ thuộc `FsaDbContext` hay `ConnectionMultiplexer` cụ thể, nhờ đó mới mock được bằng Moq trong Unit Test.

### 3.3. **CI (Continuous Integration) với GitHub Actions** mang lại giá trị gì?
- Đảm bảo **nhánh `main` luôn xanh**: mọi lần push hoặc PR đều tự động kiểm tra 3 cổng (Backend tests pass, Angular build pass, Dockerfile build pass) trên môi trường Ubuntu sạch (`ubuntu-latest`), loại bỏ triệt để tình trạng *"trên máy em chạy được"*.
- Ở bước `docker-build-check`, dùng `needs: [backend-test, frontend-build]` để tiết kiệm tài nguyên: chỉ build Docker image khi code & test đã pass.
