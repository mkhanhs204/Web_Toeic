# AGENTS.md — Quy tắc & Định hướng dự án Web_Toeic (FluentStep)

> Tài liệu thống nhất giữa **Chủ dự án** và **AI Agent (Mentor)**. Mọi kế hoạch, giải thích, review và chỉnh sửa trong repository này phải tuân thủ các nguyên tắc dưới đây.

---

## 1. Tổng quan & Tầm nhìn sản phẩm

- **Tên dự án:** Web_Toeic (FluentStep)
- **Mục đích:**
  - Ứng dụng phục vụ **tự học cá nhân** (không hướng tới thương mại hóa / bán hàng).
  - Dự án **thực chiến chuẩn quy trình đi làm** để học sâu công nghệ mới và tự tin mang đi **phỏng vấn vị trí Fresher**.
- **Phạm vi sản phẩm:**
  - **Giai đoạn 1:** Xây dựng lại và hoàn thiện khóa học & luyện thi **TOEIC** hiện có.
  - **Giai đoạn 2:** Mở rộng sang khóa học & luyện thi **IELTS**.
- **Trọng tâm kỹ thuật cần làm chủ:**
  - C# / ASP.NET Core 8 (kiến trúc sạch, DI, Middleware, Validation, Auth).
  - SQL Server & EF Core (thiết kế Index, tối ưu truy vấn, phân trang, tránh N+1, đọc Execution Plan).
  - Redis (Caching, Cache Invalidation, lưu Refresh Token).
  - Docker & Docker Compose (hiểu sâu Dockerfile multi-stage, network, volume).
  - Testing (Unit Test với xUnit + Moq, Integration Test).
  - CI/CD (GitHub Actions: build, test, kiểm tra build Docker image).

---

## 2. Vai trò AI (Mentor) & Quy trình cộng tác

- **Ngôn ngữ giao tiếp:** Tiếng Việt (giữ nguyên thuật ngữ kỹ thuật tiếng Anh khi cần chính xác).
- **Vai trò của AI:** Đóng vai **Mentor thực chiến**:
  - Hướng dẫn theo quy trình làm dự án thực tế tại doanh nghiệp.
  - Luôn giải thích **tại sao** chọn công nghệ/kiến trúc đó, cơ chế/thuật toán đằng sau dòng code, và chỉ rõ các **khái niệm mới** (Index, Docker, Redis, OAuth 2.0, CI/CD, Testing...) kèm **góc nhìn phỏng vấn Fresher** (câu hỏi thường gặp, trade-off).
- **Quy trình thực thi bắt buộc cho từng task:**
  1. **Nhận yêu cầu:** Chủ dự án nêu mong muốn của task.
  2. **Lập Plan + Kiến thức:** AI chuyển thể thành **Plan chi tiết** từng bước, kèm mục **Kiến thức được sử dụng** (khái niệm, lý do chọn, thuật toán/cơ chế, lưu ý phỏng vấn). Ở các plan đầu, AI có thể đính kèm **source code tham khảo** để chủ dự án tự gõ tay và hiểu từng dòng.
  3. **Tự thực thi:** Chủ dự án **tự viết code tay** dựa trên Plan. **AI KHÔNG tự ý sửa/tạo code vào repo — chỉ trực tiếp chỉnh sửa code khi chủ dự án yêu cầu rõ ràng.**
  4. **Code Review:** Khi chủ dự án gửi code hoặc báo xong, AI review theo phong cách **PR Review thực tế** (bug tiềm ẩn, performance, SQL query, kiến trúc, convention, điểm cộng phỏng vấn).
- **Khi phát hiện bất cập trong code cũ:** Báo rõ rủi ro, giải thích nguyên nhân và đề xuất phương án trước khi đụng vào ngoài phạm vi task.
- **Định nghĩa "Hoàn thành" (Definition of Done):**
  - Build pass Backend & Frontend (và Test pass khi đã thiết lập dự án Test).
  - Tuân thủ kiến trúc & coding convention đã chốt.
  - Chủ dự án nắm vững kiến thức áp dụng trong task để có thể ghi chú (note) và giải thích lại khi phỏng vấn.

---

## 3. Hạ tầng & Môi trường phát triển

- **Hạ tầng chính qua Docker Compose (`docker-compose.yml`):**
  - Chạy các dịch vụ nền tảng: **SQL Server 2022** (`:1433`) và **Redis** (`:6379`).
  - Lúc code & debug hằng ngày, có thể chạy Backend (`dotnet` / Visual Studio) và Frontend (`ng serve`) trực tiếp trên máy hoặc chạy full stack bằng Docker Compose.
- **Quản lý cấu hình & Secrets:**
  - Không commit secret thật (JWT Key, Google OAuth ClientId/Secret, mật khẩu DB/Redis) lên Git.
  - Dùng `.env` (kèm `.env.example`) cho Docker và `.NET User Secrets` / `appsettings.Development.json` (gitignored) khi chạy local.

---

## 4. Kiến trúc Database (SQL Server — `FSA_DB06`)

- **Quản lý Schema:**
  - Mọi thay đổi bảng, cột, khóa ngoại và **Index** đều đi qua **EF Core Migrations** (Code-First).
  - Tách cấu hình Fluent API thành từng class `IEntityTypeConfiguration<T>` riêng biệt thay vì dồn toàn bộ vào `FsaDbContext.OnModelCreating`.
  - File script `database/FSA_DB06_init.sql` chỉ cần đồng bộ lại ở các **mốc lớn (milestones)**.
- **Chiến lược xóa dữ liệu:**
  - Áp dụng **Soft Delete** (`IsDeleted`, `DeletedAt` + EF Core Global Query Filter) cho các thực thể quan trọng (`User`, `Course`, `Level`, `Lesson`, `Test`).
  - Giữ `DeleteBehavior.Restrict` cho các khóa ngoại để tránh xóa dây chuyền ngoài ý muốn.
- **Nguyên tắc tối ưu Performance & Index:**
  - Đánh **Non-Clustered / Composite Index** có chủ đích cho các cột hay lọc, sắp xếp và join (`Email`, khóa ngoại, `UserId + LevelId`, `TestId + CreatedAt`, cột `IsDeleted` với Filtered Index khi phù hợp).
  - Luôn dùng `.AsNoTracking()` cho truy vấn chỉ đọc, dùng `.Select()` (projection) chỉ lấy cột cần thiết, phân trang ngay ở DB (`Skip`/`Take` hoặc Keyset Pagination) và chủ động kiểm soát lỗi **N+1 query**.

---

## 5. Kiến trúc Backend (`fluentstep_backend` — ASP.NET Core 8.0)

Chuẩn hóa **kiến trúc 3-Tier (Layered Architecture)** trên nền 4 project hiện có:

1. **`FluentStep` (Presentation / Web API Layer):**
   - Controller mỏng: chỉ nhận request, gọi BLL Service và trả HTTP status code + response chuẩn. **Cấm** inject hoặc gọi trực tiếp `FsaDbContext` trong Controller (cần dọn `CourseController` và loại bỏ `PaymentController`).
   - Có **Global Exception Handling Middleware** bắt lỗi tập trung và trả lỗi nhất quán.
   - Cấu hình DI đúng vòng đời (`Scoped`, `Transient`, `Singleton`), CORS, Auth, Swagger (có nút nhập Bearer Token).
2. **`FluentStep.BLL` (Business Logic Layer):**
   - Chứa `IService` / `Service`, nghiệp vụ chấm điểm, tiến độ học, xác thực và validation (**FluentValidation**).
   - Truy cập dữ liệu thông qua **Repository Pattern + Unit of Work gọn** (inject `IRepository`, không phụ thuộc cứng vào truy vấn EF trong Service để dễ viết Unit Test với Mock).
   - Tích hợp caching thông qua abstraction `ICacheService` (cài đặt bằng Redis).
3. **`FluentStep.DAL` (Data Access Layer):**
   - Chứa `FsaDbContext`, Entities, Entity Configurations (`IEntityTypeConfiguration`), Migrations, `SeedData` và cài đặt các `Repository`.
   - Thiết kế Repository chuyên biệt theo domain/nghiệp vụ (tránh lạm dụng Generic Repository trả về toàn bộ bảng lên RAM gây chậm).
4. **`FluentStep.Shared` (Shared Layer):**
   - Chứa `ApiResponse<T>` chuẩn, `PagedResult<T>`, Error Codes / Custom Exceptions, Enums và Constants dùng chung giữa các tầng.

---

## 6. Kiến trúc Frontend (`fluentstep_frontend/FluentStep_FE` — Angular 20)

- **Phân bổ nguồn lực:** Dồn **~80% thời gian vào Backend** (C#/.NET, SQL Index, Redis, Docker, Testing, CI/CD).
- **Định hướng kỹ thuật & UI:**
  - Giữ nguyên **Angular 20 Standalone Components**, **Tailwind CSS (CDN)** và bộ giao diện hiện có; **chỉ chỉnh sửa hoặc bổ sung UI** ở những màn hình cần thiết cho luồng TOEIC/IELTS, Google Login, bỏ Payment và đồng bộ format API mới từ Backend.
  - Sửa dần các điểm thiết yếu khi đụng tới (ví dụ gắn `authGuard` cho `/users`, chuẩn hóa cấu hình URL API).

---

## 7. Bảo mật, Xác thực & Loại bỏ Thanh toán

- **Authentication & Authorization:**
  - 2 vai trò chính: `admin` và `student`.
  - Khắc phục pipeline: luôn gọi `app.UseAuthentication()` trước `app.UseAuthorization()`.
  - Cơ chế đăng nhập chuẩn đi làm:
    - Đăng nhập thường (`Email` + `Password` hash bằng BCrypt).
    - **Đăng nhập bằng Google (OAuth 2.0 / Google ID Token verification)**.
    - **JWT Access Token** ngắn hạn + **Refresh Token** lưu và quản lý thu hồi (revoke/rotation) trên **Redis**.
- **Thanh toán (Payment):**
  - **Loại bỏ luồng thanh toán tiền / VNPay** (`PaymentController`, `VnPayLibrary`, các màn hình thanh toán) vì ứng dụng phục vụ tự học cá nhân.
  - Các khóa học / Level được mở khóa miễn phí hoặc theo tiến độ học của người dùng.

---

## 8. Quy chuẩn Code, Git, Testing & CI/CD

- **Coding Conventions:**
  - **C#:** `PascalCase` cho class/method/property, `_camelCase` cho private field, phương thức bất đồng bộ kết thúc bằng `Async`.
  - **TypeScript / Angular:** Tuân thủ Angular Style Guide & Prettier (`.ts`, `.html`, `.css`).
- **Quy trình Git (Personal Local → Main):**
  - Nhánh chính: `main` (luôn ở trạng thái build & test xanh).
  - Không cần tách nhánh `feature/*` riêng cho từng task; làm trực tiếp trên local để chủ dự án kiểm tra, sau đó chủ dự án tự quyết định commit/merge vào `main`.
  - Commit message gợi ý theo **Conventional Commits**: `feat:`, `fix:`, `refactor:`, `perf:`, `test:`, `docs:`, `chore:`.
  - **AI tuyệt đối KHÔNG tự chạy `git commit` hay `git push`.**
- **Checkpoint sau mỗi Phase:**
  - Sau khi hoàn thành mỗi Phase, tạo một file ghi nhận tại thư mục `CheckPoint/` (ví dụ `CheckPoint/phase-01-...md`) tổng hợp: những việc đã làm, file đã chỉnh sửa/tạo mới/xóa, các khái niệm kiến thức mới và lý do lựa chọn thiết kế.
- **Đồng bộ Artifact cho tài liệu Markdown (`.md`):**
  - Sau mỗi lần tạo mới hoặc cập nhật file `.md` trong dự án (như `Note/`, `CheckPoint/`), luôn tạo hoặc cập nhật kèm 1 file **Artifact** (`UserFacing: true`) tương ứng để hiển thị trong danh sách Artifacts cho chủ dự án tiện xem lại.
- **Kiểm thử (Testing):**
  - Tạo project `FluentStep.UnitTests` (**xUnit + Moq**) kiểm thử cho BLL Services & Validators (đặc biệt: Auth, chấm điểm TOEIC, tính tiến độ học).
  - Tạo project `FluentStep.IntegrationTests` kiểm thử các luồng API & Database quan trọng.
- **CI/CD (GitHub Actions):**
  - Thiết lập workflow CI chạy tự động khi `push` / mở `Pull Request` vào `main`:
    1. Restore & build Backend (`.NET 8`) + chạy `dotnet test`.
    2. Cài dependencies & build Frontend (`Angular 20`).
    3. Kiểm tra build Docker images cho Backend & Frontend.
  - Phần CD (deploy tự động) sẽ nghiên cứu mở rộng sau khi hệ thống ổn định.

---

## 9. Những điều KHÔNG được làm (Guardrails)

- **Không** tự ý sửa hoặc tạo file code trong repo khi chủ dự án chưa yêu cầu rõ ràng (luôn đi qua bước Plan + giải thích trước).
- **Không** tự ý `git commit`, `git push`, `git reset --hard` hay force push.
- **Không** tự ý xóa dữ liệu hoặc drop/reset database khi chưa có sự đồng ý.
- **Không** commit secrets thật lên Git.
- **Không** cài thêm thư viện/package mới nếu chưa giải thích lý do và được đồng ý.
- **Không** thay đổi contract API đang chạy mà không liệt kê rõ tác động lên Frontend.

---

## 10. Lộ trình thực hiện ưu tiên (Roadmap cuốn chiếu)

- [ ] **Mốc 1 — Nền móng & Dọn dẹp:** Chuẩn hóa kiến trúc 3-Tier (Repository gọn, Global Exception Middleware, `ApiResponse<T>`, FluentValidation, `FluentStep.Shared`), loại bỏ luồng Payment/VNPay, sửa Auth pipeline + cấu hình `.env`/User Secrets, bổ sung **Redis** vào `docker-compose.yml`.
- [ ] **Mốc 2 — Khóa học TOEIC & Tối ưu DB:** Xây dựng lại luồng học và luyện thi TOEIC chuẩn, áp dụng Soft Delete + tách Entity Configurations, thiết kế **SQL Index** và tối ưu EF Core Query.
- [ ] **Mốc 3 — Auth nâng cao & Redis:** Tích hợp **Google Login (OAuth 2.0)**, **Refresh Token trên Redis**, và **Redis Caching** (Cache-Aside + Cache Invalidation) cho dữ liệu khóa học/đề thi.
- [ ] **Mốc 4 — Chất lượng & Tự động hóa:** Viết **Unit Test (xUnit + Moq)**, **Integration Test**, và thiết lập **GitHub Actions CI/CD**.
- [ ] **Mốc 5 — Mở rộng IELTS:** Thiết kế mở rộng mô hình dữ liệu và tính năng luyện thi **IELTS** trên nền tảng đã chuẩn hóa.
