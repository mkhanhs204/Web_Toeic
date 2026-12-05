# Phase 15 Checkpoint — Tách riêng 4 Màn hình Upload Dữ liệu Admin (Level • Lesson • Video • Tài liệu PDF)

> **Ngày hoàn thành:** 2026-12-05  
> **Mục tiêu:** Thay vì gộp chung toàn bộ thao tác tạo cấu trúc và tải tài nguyên lên cùng một trang, thiết kế lại khu vực Upload Admin thành **4 màn hình chuyên biệt tách rời** theo đúng quy trình làm việc (`1. Thêm Level → 2. Thêm Lesson → 3. Upload Video → 4. Upload Tài liệu PDF`), kết nối mượt qua thanh bước điều hướng và query params truyền ngữ cảnh tự động.

---

## 1. Những việc đã hoàn thành

### 1.1. Thanh điều hướng quy trình dùng chung
- Tạo [upload-workflow-nav.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-workflow-nav.component.ts): hiển thị rõ 4 bước tách rời (`1. Thêm Level` • `2. Thêm Lesson` • `3. Upload Video` • `4. Upload Tài liệu PDF`) cùng nút **Xem hiển thị User** mở thẳng khóa học phía học viên.

### 1.2. Bốn màn hình Upload chuyên biệt (Tách rời hoàn toàn)
1. **Bước 1 — Thêm & Quản lý Level / Học phần (`/admin/upload/levels`):**
   - [upload-levels.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-levels.component.ts) & [upload-levels.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-levels.component.html).
   - Chọn Khóa học → chọn Chặng mục tiêu (`Chặng 1 / 2 / 3`) + nút gợi ý nhanh (`Ngữ pháp`, `Từ vựng`, `Listening`, `Reading`) để tạo/sửa/xóa Level; cột phải gom danh sách Level theo 3 Chặng kèm nút **`Thêm Lesson →`** truyền sẵn `courseId` & `levelId`.
2. **Bước 2 — Thêm & Quản lý Lesson / Bài học (`/admin/upload/lessons`):**
   - [upload-lessons.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-lessons.component.ts) & [upload-lessons.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-lessons.component.html).
   - Bộ chọn tuần tự `Khóa học → Chặng → Học phần (Level)` + form tạo/sửa Lesson (`Tên bài`, `DayNumber`, `Skill`, `EstimatedMinutes`, `SortOrder`); danh sách bài bên phải hiển thị trạng thái Video/PDF và nút chuyển nhanh **`🎬 Video`** / **`📄 PDF`** điền sẵn ngữ cảnh bài đang chọn.
3. **Bước 3 — Upload Video bài giảng (`/admin/upload/videos`):**
   - [upload-videos.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-videos.component.ts) & [upload-videos.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-videos.component.html).
   - Dành riêng cho Video: chọn `Khóa học → Chặng → Học phần → Bài học`, lọc **Chỉ hiện bài còn thiếu Video**, nút **`Bài thiếu Video tiếp theo →`**, thêm/sửa/xóa Section Video và **Khung xem trước Video trực tiếp** (tự nhận diện YouTube, Google Drive share link và MP4/Cloudinary).
4. **Bước 4 — Upload Tài liệu PDF (`/admin/upload/documents`):**
   - [upload-documents.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-documents.component.ts) & [upload-documents.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/upload-studio/upload-documents.component.html).
   - Tách rõ 2 tab: **Tài liệu PDF của Bài học** (upload file `.pdf` trực tiếp từ máy lên `POST /api/media/upload?category=documents` lưu trong volume `uploads_data`, hoặc dán link PDF Google Drive + tạo phần tài liệu mới) và **Tài liệu PDF của Đề kiểm tra** (gắn PDF trực tiếp cho Mini/Progress/Final Test mà không mất câu hỏi đã có), đi kèm **Khung xem trước PDF trực tiếp (iframe)**.

### 1.3. Cập nhật Route, Sidebar & Dashboard Admin
- Đăng ký 4 route `/admin/upload/levels`, `/admin/upload/lessons`, `/admin/upload/videos`, `/admin/upload/documents` trong [app.routes.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/app.routes.ts).
- Sắp xếp lại [sidebar.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/shared/sidebar/sidebar.html) đưa 4 mục upload tách rời lên ngay dưới Dashboard (`1 → 4`, tiếp theo là `5. Quản lý Đề thi`).
- Cập nhật [dashboard.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/dashboard/dashboard.html) thành 4 thẻ lối tắt riêng biệt và đồng bộ menu nhanh ở [study-shell.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-shell.html).

---

## 2. Kết quả kiểm chứng

| Hạng mục | Kết quả |
|---|---|
| `npm run build` (Angular 20) | Exit `0`, không có lỗi hay cảnh báo `NG8107` ở các component mới |
| Karma `study-store.spec.ts` | **3/3 SUCCESS** |

---

## 3. Kiến thức kỹ thuật & Góc nhìn phỏng vấn Fresher

- **Single Responsibility Principle (SRP) trên tầng UI:** Mỗi màn hình Admin đảm nhiệm đúng 1 thực thể/nhiệm vụ (`Level`, `Lesson`, `Video`, `PDF`) giúp giảm độ phức tạp state, dễ bảo trì và giúp người vận hành nhập liệu hàng loạt nhanh hơn nhiều so với màn hình "ôm đồm" (God Component).
- **Context Handoff qua Query Parameters:** Truyền `?courseId=&levelId=&lessonId=` khi chuyển từ Bước 1 → Bước 2 → Bước 3 → Bước 4 giúp giữ nguyên vị trí làm việc giữa các route độc lập mà không cần lưu state toàn cục phức tạp.
- **Safe Partial Update cho Đề thi:** Khi chỉ cập nhật `documentUrl` cho một `Test`, Frontend gọi `getDetails(id)` trước rồi merge trường `documentUrl` và gửi lại `update(id, payload)` để đảm bảo danh sách câu hỏi hiện có của đề thi không bao giờ bị ghi đè rỗng.
