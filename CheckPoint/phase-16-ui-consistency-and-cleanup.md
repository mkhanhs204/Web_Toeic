# Phase 16 Checkpoint — Rà soát & Đồng bộ Giao diện Người dùng (Header/Footer thống nhất, Dọn Mockup & Note kỹ thuật)

> **Ngày hoàn thành:** 2026-12-05  
> **Mục tiêu:** Khắc phục toàn bộ điểm không ăn khớp trên giao diện người dùng: đồng bộ một Header & Footer duy nhất cho tất cả các trang học viên, loại bỏ hoàn toàn phần giao diện mockup thừa và các ghi chú mang tính kỹ thuật/nội bộ (`SQL Server`, `Đồng bộ từ Admin`, `Studio bản mẫu`, `JWT`, stack công nghệ ở footer), đồng thời chuẩn hóa luồng điều hướng của toàn bộ nút bấm.

---

## 1. Các vấn đề đã rà soát và xử lý triệt để

### 1.1. Đồng bộ Header & Footer trên mọi trang người dùng
- **Trước đây:** Các trang `/`, `/learn/*` dùng header/footer custom (`.mast` / `.foot` trong `StudyShell`), trong khi `/users/viewcourse/*` dùng `<app-header>` & `<app-footer>`, còn `/commingsoon` không có header/footer.
- **Đã xử lý:**
  - Cập nhật [study-shell.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-shell.ts) và [study-shell.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-shell.html) dùng chung trực tiếp `<app-header>` và `<app-footer>`.
  - Chuẩn hóa [header.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/header/header.html) & [header.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/header/header.ts):
    - Xóa toàn bộ fragment link hỏng (`/#programs`, `/#roadmap`).
    - Menu thống nhất 5 mục rõ ràng: `Trang chủ (/)`, `Lộ trình TOEIC (/users/viewcourse/1)`, `Thư viện đề (/learn/practice)`, `Hôm nay (/learn/today)`, `IELTS Sắp mở (/commingsoon)`.
    - Nút **Quản trị** chỉ hiển thị duy nhất khi tài khoản đang đăng nhập thực sự có quyền `admin`; người học bình thường không bao giờ thấy menu Admin.
  - Làm sạch [footer.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/footer/footer.html): cập nhật mốc chặng `0–300+ → 300–600+ → 600–800+`, bỏ dòng tech-stack dev (`ASP.NET Core 8 • Angular 20 • SQL Server • Redis`) và bỏ liên kết Admin ở footer.

### 1.2. Loại bỏ toàn bộ Mockup thừa & Ghi chú nội bộ/kỹ thuật
- Làm sạch toàn diện [learning-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.html) & [learning-page.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.ts):
  - Xóa sạch toàn bộ nhãn/nút nội bộ: `DỮ LIỆU THẬT TỪ ADMIN (SQL SERVER)`, `↻ Đồng bộ từ Admin`, `✓ Live SQL Server`, `ĐỀ THI TỪ ADMIN (SQL SERVER)`, `Studio bản mẫu`, `(JWT)`, `Khóa học mẫu tương tác`.
  - **Trang chủ (`/`):** Chỉ hiển thị khóa học TOEIC thật (kèm lối vào nhanh 3 chặng `0–300+`, `300–600+`, `600–800+`) và thẻ `IELTS Academic (Sắp mở)`.
  - **Thư viện đề (`/learn/practice`):** Chỉ hiển thị bộ đề thi thật từ hệ thống, có bộ lọc theo Chặng (`Chặng 1 / 2 / 3`) và ô tìm kiếm tên đề.
  - **Hôm nay (`/learn/today`) & Khóa học (`/learn/courses`):** Gắn thẳng vào khóa học TOEIC 3 chặng thật, bỏ toàn bộ khóa học mẫu giả.
- Dọn các route mockup trong [study.routes.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study.routes.ts): chuyển hướng `/program/toeic` → `/users/viewcourse/1`, `/program/ielts` → `/commingsoon`, `/studio/*` → `/admin/dashboard`, `/account/*` → `/login`.

### 1.3. Chuẩn hóa luồng đi của nút bấm & Ngôn ngữ hiển thị
- Mở quyền xem công khai cho lộ trình (`/users/viewcourse/:id` và `/users/viewcourse/:id/stage/:stageNumber`) trong [app.routes.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/app.routes.ts) để khách bấm `Lộ trình TOEIC` trên Header xem ngay giới thiệu & 3 chặng; chỉ yêu cầu đăng nhập khi vào phòng học video (`/users/lessonpage`) hoặc phòng thi (`/users/start-test/*`).
- Thiết kế lại [commingsoon.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/commingsoon/commingsoon.ts) & [commingsoon.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/commingsoon/commingsoon.html) có `<app-header>` / `<app-footer>`, bỏ đồng hồ đếm ngược giả `00:00:00` và nút `Notify Me` chết, thay bằng nút quay về `Khám phá lộ trình TOEIC` và `Về trang chủ`.
- Làm sạch thông báo trạng thái trống trên [courseview-level.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.html), [stage-detail.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/stage-detail/stage-detail.component.html), [lessonpage.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/lessonpage/lessonpage.html) (bỏ mọi nhắc tới "trang Quản trị" hay từ kỹ thuật "section").
- Việt hóa và sửa điều hướng tương đối bị thiếu dấu `/` trên [start-test.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/start-test/start-test.component.html), [start-test.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/start-test/start-test.component.ts), [viewtestdetail.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/viewtestdetail/viewtestdetail.component.html) và [viewtestdetail.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/viewtestdetail/viewtestdetail.component.ts).

---

## 2. Kết quả kiểm chứng

| Hạng mục | Kết quả |
|---|---|
| Grep toàn bộ HTML người dùng (`study/`, `users/`, `components/`) | **0** vết sót của `SQL Server`, `Đồng bộ từ Admin`, `Studio bản mẫu`, `JWT`, `#programs`, `#roadmap`, `ASP.NET Core`, `Redis` |
| `npm run build` (Angular 20) | Exit `0`, không còn cảnh báo compiler mới; chunk `study-routes` giảm từ `118.4 kB` xuống **`41.8 kB`** |
| Karma `study-store.spec.ts` | **3/3 SUCCESS** |
