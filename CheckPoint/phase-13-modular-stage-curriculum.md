# Phase 13 Checkpoint — Chia nhỏ Chặng TOEIC thành 8 Học phần Chuyên biệt (Ngữ pháp • Từ vựng • Listening)

> **Ngày hoàn thành:** 2026-12-05  
> **Mục tiêu:** Chấm dứt tình trạng dồn chung Ngữ pháp, Từ vựng, Reading và Listening vào cùng một Level phẳng; tái cấu trúc toàn bộ khóa TOEIC thành **3 Chặng mục tiêu × 8 Học phần (`Level`) chuyên biệt** theo đúng thứ tự khoa học & Study Plan PREP trên cả SQL Server, Admin Content Hub và giao diện Học viên, đồng thời dọn sạch dữ liệu mẫu rác cũ mà không làm mất bài học/tài liệu đã nhập.

---

## 1. Những việc đã hoàn thành

### 1.1. Backend — Seeder 3 Chặng × 8 Học phần (Zero-Data-Loss Re-parenting + Soft-Delete Cleanup)
- Tái cấu trúc [ToeicDriveOutlineSeeder.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/ToeicDriveOutlineSeeder.cs):
  - Khởi tạo/cập nhật **8 Học phần chuyên biệt** (`SortOrder = 1..8`) chia theo 3 Chặng (`TargetScore = 300 / 600 / 800`, `Difficulty = 1 / 2 / 3`):
    - **Chặng 1 (`0–300+`):** `1.1 Ngữ pháp Nền tảng` (`7` bài, `26` phần, `4` Mini Test) • `1.2 Từ vựng Cơ bản` (`8` cụm / 25 chủ đề, `30` phần, `1` Final Test).
    - **Chặng 2 (`300–600+`):** `2.1 Ngữ pháp & Đọc hiểu (Reading Part 5–7)` (`13` bài, `21` phần, `1` Progress Test Reading) • `2.2 Từ vựng Trung cấp` (`10` bài, `21` phần, `2` Mini Test) • `2.3 Luyện nghe Thực chiến (Listening Part 1–4)` (`12` bài, `12` phần, `2` Test: Progress Listening + Final Test 600+).
    - **Chặng 3 (`600–800+`):** `3.1 Ngữ pháp Nâng cao & Reading (Part 5–7)` (`13` bài, `15` phần, `2` Mini Test) • `3.2 Từ vựng Chuyên sâu` (`15` bài, `16` phần, `1` Mini Test) • `3.3 Listening Bẫy đề & Chữa đề Thực chiến (Part 1–7)` (`13` bài, `21` phần, `2` Test: Giữa kỳ + Cuối khóa 800+).
  - **Bảo toàn dữ liệu trong cùng 1 Transaction:** Tự động di chuyển (`LevelId`) các bài học/đề thi đã tồn tại từ 3 Level gộp cũ sang đúng Học phần mới, ưu tiên khớp `LegacyTitle` trước `Title` và bỏ tiền tố dài (`[Ngữ pháp Plus]`, `[TOEIC 600+]`, `[Từ vựng...]`) để tên bài gọn gàng.
  - **Dọn dữ liệu cũ an toàn (Soft Delete):** Đánh dấu `IsDeleted = true` cho 3 Level gộp cũ, 15 bài mẫu rác từ template cũ (`Angular Framework`, `RESTful API`, `Database và SQL`...) và các bản sao trùng tên; giữ nguyên mọi bài học/đề thi tự tạo của người dùng.
- Cập nhật [CourseController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/CourseController.cs): bổ sung xóa cache Redis prefix `levels:` cùng với `courses:` và `tests:` ngay sau `POST /api/Course/seed-drive-outline`.

### 1.2. Frontend — Utility gom nhóm dùng chung (DRY)
- Tạo [stage-grouping.util.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/utils/stage-grouping.util.ts):
  - Cung cấp `groupLevelsIntoStages()`, `classifyModuleTrack()` và `stripStagePrefix()` dùng chung cho cả Admin và Học viên.
  - Tự động phân nhóm `Level[]` thành các `StageGroup` (`Chặng 1`, `Chặng 2`, `Chặng 3`) và gắn màu phân biệt từng mảng (`Ngữ pháp`, `Ngữ pháp & Reading`, `Từ vựng`, `Listening`).

### 1.3. Frontend — Admin Content Hub (`/admin/content-hub`)
- Nâng cấp [content-hub.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/content-hub/content-hub.component.ts) và [content-hub.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/content-hub/content-hub.component.html):
  - Cây bên trái nâng lên **2 tầng accordion:** **Chặng mục tiêu** → **Các Học phần con** kèm số bài, tiến độ Video riêng từng học phần (`🎬 X/Y`), nút `+ Học phần` điền sẵn `TargetScore`/`Difficulty`, nút `+ Thêm Bài học` và `+ Đề của Học phần`.

### 1.4. Frontend — Giao diện Học viên (`courseview-level` & `/learn/courses`)
- Nâng cấp [courseview-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.ts) và [courseview-level.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.html):
  - Hiển thị 3 Chặng lớn trên stepper dọc kèm chip xem nhanh các Học phần.
  - Khi mở từng Chặng, hỗ trợ **2 chế độ xem** ngay trên thanh tab:
    1. **Theo từng Học phần chuyên biệt** (`1.1 Ngữ pháp`, `1.2 Từ vựng`, `2.1 Ngữ pháp & Reading`, `2.2 Từ vựng`, `2.3 Listening`...) kèm nút `Vào học học phần này` và `Đề kiểm tra học phần`.
    2. **Lộ trình theo ngày (`Day 1 → N`)** ghép xen kẽ tất cả bài trong Chặng đúng thứ tự ngày của PREP Study Plan.
- Cập nhật [learning-page.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.ts) và [learning-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.html) để thẻ khóa học SQL Server trên `/learn/courses` và `/` hiển thị gọn `3 chặng • 8 học phần` phân tách rõ từng học phần.

---

## 2. Kết quả kiểm chứng thực tế

| Hạng mục | Kết quả thực tế |
|---|---|
| `docker compose up -d --build backend` | Build & khởi động thành công (`web_toeic_backend` chạy cùng SQL Server & Redis Healthy) |
| `POST /api/Course/seed-drive-outline` | Tạo 8 học phần mới, di chuyển toàn bộ bài hợp lệ, dọn sạch dữ liệu mẫu rác + trùng lặp |
| Gọi lại `POST /api/Course/seed-drive-outline` | Trả về `+0 học phần mới, +0 bài mới, chuyển 0 bài, +0 phần học, +0 đề, dọn 0 mục cũ` (100% idempotent) |
| `GET /api/Course/1/details` + `GET /api/Test` | Đúng tròn **8 học phần • 91 bài học • 162 phần học • 15 đề kiểm tra** phân bố chuẩn vào 3 chặng |
| `dotnet test FluentStep.sln -v minimal` | **29/29 Unit Tests + 5/5 Integration Tests = 34/34 Passed** |
| `npm run build` (Angular) | Exit `0` (`7.724s`) |
| Karma `study-store.spec.ts` | **3/3 SUCCESS** |

---

## 3. Kiến thức kỹ thuật & Góc nhìn phỏng vấn Fresher

1. **Zero-Data-Loss Re-parenting trong Database Transaction (ACID):** Di chuyển khóa ngoại `Lesson.LevelId` và `Test.LevelId` sang các node mới trước khi Soft-Delete node cha cũ trong cùng `BeginTransactionAsync()` đảm bảo nếu xảy ra lỗi giữa chừng thì `RollbackAsync()` khôi phục nguyên trạng, không bao giờ để dữ liệu rơi vào trạng thái mồ côi.
2. **Logical Grouping thay vì Over-Normalization:** Tận dụng cột `TargetScore` + `Difficulty` đã có sẵn để gom `Level` thành tầng `Stage → Module` giúp giữ nguyên toàn bộ Schema & REST API đang chạy mà vẫn áp dụng đồng nhất cho cả TOEIC và IELTS sau này.
3. **Cache Invalidation đa prefix (`courses:`, `levels:`, `tests:`):** Khi một thao tác thay đổi cấu trúc liên quan nhiều thực thể, cần rà soát tất cả service có cache để invalidate đủ prefix — tránh trường hợp `/api/Course/1/details` đã mới nhưng `/api/Level/course/1` vẫn trả dữ liệu cũ.
4. **Dual-View UX (Topic View vs Chronological View):** Lưu song song `LevelId` (theo phân môn) và `DayNumber` (theo lịch học) cho phép cùng 1 nguồn dữ liệu hiển thị được cả góc nhìn học theo chuyên đề lẫn học theo ngày mà không phải nhân bản dữ liệu.
