# Phase 12 Checkpoint — Admin Content Hub & Khởi tạo Đầu mục TOEIC PREP (Google Drive)

> **Ngày hoàn thành:** 2026-12-05  
> **Mục tiêu:** Tổ chức lại luồng upload dữ liệu trong trang Admin theo đúng cây thứ bậc `Course → Level → Lesson → Section (Video + PDF) / Flashcard / Test`, khởi tạo sẵn toàn bộ khung đầu mục khớp Google Drive `05. KHÓA LUYỆN THI TOEIC PREP ( 2 kỹ năng )` vào SQL Server (`FSA_DB06`) với các ô Video/PDF để trống để chủ dự án tự tải lên dần, đồng thời khắc phục cấu hình phục vụ file tĩnh `/uploads` và gắn Docker Volume bền vững.

---

## 1. Những việc đã hoàn thành

### 1.1. Backend — Seeder đầu mục TOEIC PREP (Idempotent) & API
- Tạo [ToeicDriveOutlineSeeder.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/ToeicDriveOutlineSeeder.cs):
  - Khởi tạo **idempotent** toàn bộ khung đầu mục bám sát 3 file PDF lộ trình chính thức (`0 - 300.pdf`, `300 - 600.pdf`, `600 - 800+.pdf`) và 6 thư mục trên Google Drive:
    - **Chặng 1 (`0 - 300+`):** Khóa Ngữ Pháp Plus (7 bài) + Từ Vựng Cơ Bản (25 chủ đề gộp nhóm theo Study Plan) + 5 Mini Tests.
    - **Chặng 2 (`300 - 600+`):** Từ Vựng Trung Cấp (10 chủ đề) + TOEIC 600+ (25 bài) + 2 Mini Tests + Progress Test 1, 2 & Final Test.
    - **Chặng 3 (`600 - 800+`):** Từ Vựng Chuyên Sâu (15 chủ đề) + TOEIC 800+ (27 bài, gồm bài ôn tập Part 6–7) + Progress Tests & Final Test.
  - Mọi `Section` được tạo mới đều để trống `VideoUrl = ""` và `DocumentUrl = null` để chủ dự án tự dán link video / tải file PDF thủ công qua Admin; không chèn link Google Drive vào sẵn.
  - Gắn sẵn metadata `DayNumber`, `Skill`, `EstimatedMinutes` để giao diện học viên hiển thị đúng lộ trình ngày học và kỹ năng.
- Cập nhật [SeedData.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/SeedData.cs) bổ sung phương thức `SeedDriveOutlineAsync(CancellationToken)`.
- Cập nhật [CourseController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/CourseController.cs) thêm endpoint `POST /api/Course/seed-drive-outline` (`[Authorize(Roles = "admin")]`) và tự động xóa cache Redis (`courses:`, `tests:`) sau khi seed.

### 1.2. Backend & Hạ tầng — Sửa phục vụ file upload tĩnh (`/uploads`) & Volume bền vững
- Khi kiểm tra `docker logs web_toeic_backend`, phát hiện cảnh báo `StaticFileMiddleware: The WebRootPath was not found: /app/wwwroot` khiến file upload PDF/MP3/Ảnh qua `MediaController` có nguy cơ trả về `404`.
- Sửa [Program.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Program.cs):
  - Thiết lập tường minh `builder.Environment.WebRootPath`, tạo sẵn thư mục `wwwroot/uploads`.
  - Đưa `app.UseCors()` lên trước `app.UseStaticFiles(...)` và truyền `StaticFileOptions` dùng `PhysicalFileProvider(uploadsRoot)` ánh xạ `RequestPath = "/uploads"`.
- Cập nhật [docker-compose.yml](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/docker-compose.yml):
  - Thêm named volume `uploads_data:/app/wwwroot/uploads` cho service `backend` để toàn bộ PDF, MP3, hình ảnh đã upload không bị mất khi rebuild container.

### 1.3. Frontend — Trung tâm Nội dung & Upload tập trung (`/admin/content-hub`)
- Thêm `seedDriveOutline()` vào [course.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/course.service.ts).
- Tạo mới [content-hub.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/content-hub/content-hub.component.ts) và [content-hub.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/content-hub/content-hub.component.html):
  - **Thanh điều khiển trên cùng:** Chọn khóa học, tạo nhanh Course / Level / Lesson, nút **Khởi tạo đầu mục TOEIC PREP (Drive)** (an toàn khi bấm lại), bộ đếm tiến độ số phần đã có Video và đã có PDF.
  - **Cây nội dung bên trái (`Course → Level → Lesson` & `Level Tests`):** Tìm kiếm theo tên bài, lọc theo kỹ năng (`Grammar`, `Vocabulary`, `Listening`, `Reading`) và nút lọc **Chưa up Video** để biết bài nào còn trống; có nút `+ Đề cuối chặng` ngay tại từng Level.
  - **Khu vực upload bên phải (3 tab):**
    1. **Video & PDF (`Sections`):** Dán link video (YouTube/Google Drive/MP4) + upload PDF trực tiếp hoặc dán link tài liệu, thêm/sửa/xóa Section ngay tại chỗ.
    2. **Flashcards (Từ vựng):** Thêm/sửa/xóa thẻ từ vựng và upload file nghe `.mp3` trực tiếp.
    3. **Bài Test trong bài (`Lesson Tests`):** Liệt kê các bài kiểm tra gắn với bài học và nút đi thẳng tới form tạo đề đã chọn sẵn `courseId`, `levelId`, `lessonId`.
  - Có nút **Xem thử phía học viên** mở thẳng màn hình học của học viên để kiểm tra hiển thị.
- Cập nhật điều hướng & liên kết:
  - Đăng ký route `/admin/content-hub` trong [app.routes.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/app.routes.ts).
  - Thêm mục **Nội dung & Upload** ngay dưới Dashboard trong [sidebar.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/shared/sidebar/sidebar.html).
  - Thêm thẻ truy cập nhanh vào [dashboard.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/dashboard/dashboard.ts) và [dashboard.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/dashboard/dashboard.html).
  - Cập nhật liên kết quản trị trong [study-shell.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-shell.html) trỏ thẳng vào `/admin/content-hub`.
  - Cập nhật [upload-test-lesson.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/test/upload-test-lesson/upload-test-lesson.ts) và [upload-test-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/test/upload-test-level/upload-test-level.ts) tự động đọc query params (`courseId`, `levelId`, `lessonId`) để điền sẵn dropdown khi chuyển từ Content Hub sang.

---

## 2. Kết quả kiểm chứng thực tế

| Hạng mục | Lệnh / Endpoint kiểm tra | Kết quả thực tế |
|---|---|---|
| **Rebuild Docker Backend** | `docker compose up -d --build backend` | Build & chạy thành công, tạo volume `web_toeic_uploads_data`, không còn cảnh báo `WebRootPath` |
| **Seed đầu mục lần 1** | `POST /api/Course/seed-drive-outline` | `CourseId=1` (`Khóa học Toeic`): `+0 chặng` (khớp 3 chặng sẵn có), `+91 bài học`, `+162 phần học`, `+15 đề thi` |
| **Kiểm tra dữ liệu User API** | `GET /api/Course/1/details` | `Level 1 (0-300+)`: `22` bài / `79` phần; `Level 2 (300-600+)`: `39` bài / `54` phần; `Level 3 (800+)`: `45` bài / `52` phần |
| **Kiểm tra Idempotency (lần 2)** | `POST /api/Course/seed-drive-outline` | Trả về `+0 chặng, +0 bài học, +0 phần học, +0 đề thi` (không tạo trùng dữ liệu) |
| **Smoke test Upload & Static URL** | `POST /api/media/upload?category=documents` → `GET /uploads/documents/...pdf` | Upload `200 OK`, truy cập lại file tĩnh trả về **HTTP 200** (đã dọn file test sau khi kiểm tra) |
| **Backend Unit & Integration Tests** | `dotnet test FluentStep.sln -v minimal` | **29/29 Unit Tests + 5/5 Integration Tests = 34/34 Passed** |
| **Frontend Angular Build** | `npm run build` | Exit `0` (`11.699s`) |
| **Frontend Karma Unit Tests** | `npx ng test --include=src/app/study/study-store.spec.ts --watch=false --browsers=ChromeHeadless` | **3/3 SUCCESS** |

---

## 3. Kiến thức kỹ thuật & Góc nhìn phỏng vấn Fresher

1. **Idempotent Seeding (Khởi tạo dữ liệu lũy đẳng):**
   - Trong thực tế, API seed hoặc migration dữ liệu danh mục có thể bị gọi lại nhiều lần (retry mạng, bấm nhầm nút, restart container). Thiết kế seeder luôn kiểm tra bản ghi đã tồn tại theo khóa nghiệp vụ (tên Level/Lesson/Section/Test trong phạm vi cha) trước khi insert đảm bảo gọi 1 lần hay 10 lần đều cho cùng một trạng thái DB, không gây nhân bản rác.
2. **`PhysicalFileProvider` & thứ tự Middleware (`UseCors` trước `UseStaticFiles`):**
   - Trong ASP.NET Core, `WebApplication.CreateBuilder` chốt `WebRootPath` lúc khởi tạo; trong Docker container nếu thư mục `wwwroot` chưa tồn tại ở thời điểm build image thì `UseStaticFiles()` mặc định sẽ bỏ qua. Cấu hình `StaticFileOptions` với `PhysicalFileProvider` chỉ rõ thư mục vật lý `/app/wwwroot/uploads` và đặt sau `UseCors()` giúp Frontend ở origin khác (`localhost:4200`) tải được PDF/MP3 từ Backend (`localhost:5275`) mà không dính lỗi `404` hay CORS.
3. **Docker Named Volume cho tài nguyên người dùng upload:**
   - Container filesystem là tạm thời (ephemeral): mỗi lần chạy `docker compose up -d --build`, layer writable cũ bị xóa. Gắn named volume (`uploads_data:/app/wwwroot/uploads`) tách dữ liệu upload khỏi vòng đời container — đây là câu hỏi rất hay gặp khi phỏng vấn về Docker/Stateful vs Stateless container.
4. **Cache Invalidation theo prefix sau thao tác ghi hàng loạt:**
   - Khi seed mới hàng loạt bài học và đề thi qua `POST /api/Course/seed-drive-outline`, việc xóa các key Redis liên quan (`courses:`, `tests:`) đảm bảo giao diện học viên gọi `GET /api/Course/1/details` thấy ngay dữ liệu mới thay vì đọc stale cache.
