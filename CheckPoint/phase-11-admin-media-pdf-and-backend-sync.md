# Checkpoint Phase 11 — Hỗ trợ PDF Tài liệu, Upload Media (Admin) & Đồng bộ Dữ liệu SQL Server lên Giao diện User

> **Ngày hoàn thành:** 2026-12-05
> **Kế hoạch gốc:** [toeic_drive_content_organization_plan.md](file:///C:/Users/Admin/.gemini/antigravity/brain/e64b3f2b-c911-4273-83b2-6d28d5a88213/toeic_drive_content_organization_plan.md)
> **Mục tiêu:** Cho phép chủ dự án tự tay tạo cấu trúc khóa học TOEIC khớp Google Drive trên trang Admin (`/admin/*`), đính kèm Video + File PDF lý thuyết/đề thi + Audio MP3 + Ảnh (dán link Google Drive hoặc Upload trực tiếp từ máy) và hiển thị đồng bộ ngay lập tức lên giao diện User.

---

## 1. Những việc đã thực hiện

### Bước 1 — Backend Schema (EF Core Migration) & Media Upload API
- **Mở rộng Entity & Fluent API:** Thêm trường `DocumentUrl` (`nvarchar(500)`, nullable) vào [Section.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Models/Section.cs) và [Test.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Models/Test.cs) cùng cấu hình trong [SectionConfiguration.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Configurations/SectionConfiguration.cs) và [TestConfiguration.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Configurations/TestConfiguration.cs).
- **EF Core Migration mới:** Tạo migration [20261204221245_AddDocumentUrlToSectionsAndTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Migrations/20261204221245_AddDocumentUrlToSectionsAndTests.cs) (tự động migrate khi Backend khởi động nhờ `dbContext.Database.Migrate()`).
- **Cập nhật DTO, Mapping & Service:** Bổ sung `Document_Url` vào `SectionDto`, `SectionResponseDto`, `CreateSectionDto`, `CourseSectionDetailDto`; bổ sung `TargetScore`, `DayNumber`, `Skill`, `EstimatedMinutes` vào `CourseDetailsDto` ([CourseDtos.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/CourseDtos.cs), [CourseMappings.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Mappings/CourseMappings.cs)); bổ sung `DocumentUrl` vào `TestDetailDto`, `ToeicTestViewDto`, `ToeicTestUpsertDto`, `TestUploadDto`, [TestMappings.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Mappings/TestMappings.cs), [TestService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/TestService.cs).
- **Media Upload API & Static Files:** Tạo [MediaController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/MediaController.cs) (`POST /api/media/upload`, `[Authorize(Roles = "admin")]`, giới hạn 25 MB, chỉ cho phép `.pdf`, `.mp3`, `.wav`, `.m4a`, `.ogg`, `.png`, `.jpg`, `.jpeg`, `.webp`, lưu vào `wwwroot/uploads/{category}/`) và bật `app.UseStaticFiles()` + tạo sẵn thư mục `wwwroot/uploads` trong [Program.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Program.cs).

### Bước 2 — Nâng cấp Trang Quản trị Admin (`/admin/*`)
- **Service Media dùng chung ([media.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/media.service.ts)):** Hỗ trợ upload tệp lên `/api/Media/upload` và tự động chuyển đổi link chia sẻ Google Drive sang URL nhúng (`toEmbedUrl` cho Video/PDF iframe) hoặc URL phát trực tiếp (`toDirectMediaUrl` cho Audio MP3 & Ảnh).
- **Lesson & Section Editors:**
  - [addlesson.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/addlesson/addlesson.ts) & [addlesson.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/addlesson/addlesson.html): thêm ô nhập **PDF Tài liệu** + nút **Upload PDF**.
  - [lessonlist.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/lessonlist/lessonlist.ts) & [lessonlist.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/lessonlist/lessonlist.html): thêm cột **PDF Tài liệu** (có xem nhanh, sửa inline & upload PDF ngay trong bảng và trong modal `Add Section`).
  - [lessondetail.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/lessondetail/lessondetail.ts) & [lessondetail.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/lessondetail/lessondetail.html): thay thế placeholder rỗng bằng trang quản lý CRUD Sections đầy đủ (Video, PDF + Upload, Theory, SortOrder).
- **TOEIC Test Builders:**
  - [toeic-group-builder.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/toeic-group-builder/toeic-group-builder.component.ts) & `.html`: thêm nút **Upload MP3** và **Upload Ảnh** ngay cạnh ô `Audio URL` & `Image URL`.
  - [upload-test-lesson.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/upload-test/upload-test-lesson.ts), [upload-test-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/upload-test/upload-test-level.ts), [edittest.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/edittest/edittest.component.ts): mở khóa chọn **Course** động từ `CourseService.getAll()` và thêm trường **PDF Đề thi (`documentUrl`)** + nút **Upload PDF**.

### Bước 3 — Đồng bộ Giao diện User với SQL Server & Trình xem PDF
- **Phòng học ([lessonpage.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/lessonpage/lessonpage.ts) & `.html`):** Hiển thị khung xem **PDF nhúng (`<iframe>`)** + nút **Mở toàn màn hình** ngay trong tab **Lý thuyết** khi Section có `document_Url`.
- **Phòng thi ([start-test.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/start-test/start-test.component.ts) & `.html`):** Bổ sung nút bật/tắt **Xem đề PDF** khi đề thi có `documentUrl`, và chuẩn hóa link Google Drive/relative `/uploads/` cho Audio MP3 & Ảnh qua `MediaService.toDirectMediaUrl()`.
- **Cổng học tập mới ([study-store.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-store.ts), [study-shell.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-shell.ts), [learning-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.html)):** Tự động gọi Backend API (`CourseService`, `TestService`) để hiển thị trực tiếp các **Khóa học, Chặng học và Đề thi thật** bạn tạo trong `/admin/*` lên Trang chủ (`/`), trang Khóa học (`/learn/courses`) và Thư viện đề (`/learn/practice`), kèm nút **↻ Đồng bộ từ Admin** và lối tắt mở `/admin/dashboard` + `/login` trên menu tài khoản.

---

## 2. Kết quả Kiểm chứng Build & Test

- **EF Core Migration:** Sinh thành công `20261204221245_AddDocumentUrlToSectionsAndTests.cs`.
- **Backend `.NET 8` Tests (`dotnet test FluentStep.sln`):**
  - `FluentStep.UnitTests`: **29/29 passed** (`0` failed).
  - `FluentStep.IntegrationTests`: **5/5 passed** (`0` failed).
- **Frontend Angular Build (`npm run build` / `ng build`):** **Pass** (exit code `0`, `10.769s`).
- **Frontend Unit Tests (`study-store.spec.ts` trên Karma `ChromeHeadless`):** **3/3 passed**.

> **Lưu ý khi sử dụng thực tế:** Vì Backend vừa có thêm migration `AddDocumentUrlToSectionsAndTests` và `MediaController`, nếu bạn đang chạy Backend qua Docker Compose thì hãy rebuild container `backend` 1 lần bằng lệnh `docker compose up -d --build backend` để SQL Server tự áp dụng migration mới và bật API upload file nhé!
