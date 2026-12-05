# Checkpoint Phase 09 — Thiết kế lại Giao diện Trang chủ, Lộ trình & Phòng học (Phong cách Prep.vn)

> **Ngày hoàn thành:** 2026-12-05
> **Kế hoạch gốc:** [prep_ui_redesign_plan.md](file:///C:/Users/Admin/.gemini/antigravity/brain/e64b3f2b-c911-4273-83b2-6d28d5a88213/prep_ui_redesign_plan.md)
> **Trạng thái Build Frontend:** `npm run build` (`ng build`) pass (exit code `0`, `13.250s`, không lỗi TypeScript/Template).

---

## 1. Những việc đã thực hiện

### Phase 1 — Design System, Brand Identity & Global Chrome
- Cập nhật thương hiệu từ `"LearnPlatform"` sang **FluentStep** (`TOEIC • IELTS Prep`).
- Nâng cấp font chữ sang **`Be Vietnam Pro`** (Google Fonts) tối ưu hiển thị tiếng Việt sắc nét.
- Chuẩn hóa bảng màu phong cách EdTech hiện đại lấy cảm hứng từ Prep.vn:
  - `primary`: `#0071F9` (`primary-hover`: `#005AD0`)
  - `navy`: `#0A2540`
  - `secondary`: `#6366F1`
  - `success`: `#10B981`, `accent`: `#F59E0B`
  - `background-light`: `#F5F8FC`, `border-light`: `#E6ECF5`
- Thiết kế lại **Header** dạng sticky glassmorphism (`backdrop-blur-md`), có menu responsive cho mobile (`mobileMenuOpen`), điều hướng trực tiếp tới Chương trình, Lộ trình TOEIC và IELTS (`Sắp mở`).
- Thiết kế lại **Footer** nền Navy `#0A2540` sạch sẽ, bỏ các link Pricing/Instructors cũ không phù hợp mục tiêu tự học cá nhân.

### Phase 2 — Trang chủ mới (`homepage`)
- **Split Hero hiện đại:** Tiêu đề nổi bật mục tiêu `TOEIC 450 → 850+`, CTA tự động đổi lời chào nếu người dùng đã đăng nhập (`Tiếp tục lộ trình học`), kết hợp khối **Interactive Study Dashboard Preview** bên phải.
- **Khối Chương trình học (`#programs`):** Kết nối dữ liệu thật từ `CourseService.getAll()` (TOEIC Listening & Reading) cùng thẻ **IELTS Academic (Giai đoạn 2 — Sắp mở)**, loại bỏ hoàn toàn các khóa học giả (`$49.99`, `Modern Web Development`...), khối `Pricing Plans` và Testimonials giả.
- **Khối Lộ trình tương tác (`#roadmap`):** Lấy dữ liệu chặng học từ `LevelService.getByCourse()`, cho phép chuyển đổi 3 tab mục tiêu (`0 → 450+`, `450 → 650+`, `650 → 850+`) và bấm **"Học chặng này ngay"** để nhảy thẳng tới `/users/lessonpage?levelId={id}`.
- **Bento Grid 4 tính năng cốt lõi (`#features`):** Lộ trình Day-by-Day, Flashcards 2 mặt, Phòng thi Part 1–7, và Thang điểm 990 + Transcript.

### Phase 3 — Trang Lộ trình Khóa học (`courseview-level`)
- Bổ sung **Course Overview Hero Banner** hiển thị tên khóa học (`CourseService.getById`), tổng số chặng, tổng số bài học, tiến độ hoàn thành khóa học (%) từ `UserProgressService.getCourseProgress()` và nút **"Tiếp tục học ngay"**.
- Chuyển từ 3 card đơn giản sang **Vertical Study Stepper**:
  - Mỗi chặng hiển thị số thứ tự, badge `Target {targetScore}+`, số bài học, mô tả và 2 nút hành động: **"Vào học chặng này"** & **"Làm bài Checkpoint"** (`/users/start-test/level/:levelId`).
  - Danh sách xem trước các bài học trong từng chặng (`LessonService.getByLevel`) kèm `Day`, badge kỹ năng tô màu phân biệt (`Listening`, `Reading`, `Grammar`, `Vocabulary`) và thời lượng (`phút`); bấm vào từng bài mở thẳng `lessonpage` đúng bài đó (`?levelId=...&lessonId=...`).

### Phase 4 — Không gian Học bài (`lessonpage`)
- **Sửa lỗi cấu trúc HTML:** Loại bỏ thẻ `<!DOCTYPE html><html><head><script src="tailwindcss">` từng bị lồng sai bên trong component template.
- **Sửa điều hướng & thông tin người dùng:** Thay toàn bộ link `#` thành `routerLink` thật về `/` và `/users/viewcourse/:id`; hiển thị **Avatar thật** từ `AuthService.getCurrentUser()` thay URL Google hardcode.
- **Hỗ trợ query param `lessonId`:** Cho phép mở đúng bài học được chọn từ trang Lộ trình (`selectInitialLesson()`).
- **Tìm kiếm bài học thật (`lessonSearchQuery`):** Lọc nhanh bài học trong sidebar theo tên bài, `Day X`, kỹ năng (`Listening`, `Reading`...) hoặc tên section.
- **Ghi chú tự động lưu (`localStorage`):** Tab **Ghi chú cá nhân** tự động lưu theo `lessonId` và hiển thị badge *"Đã lưu tự động"*.
- **Nâng cấp UI Tab & Sidebar:** Chuyển sang Pill Tabs (mặc định mở tab **Lý thuyết**), nâng cấp thẻ Flashcard 2 mặt kèm thanh % từ đã nhớ, và làm nổi bật nút **Checkpoint cuối chặng**.

---

## 2. Danh sách File đã Chỉnh sửa

- [index.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/index.html)
- [main.js](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/assets/main.js)
- [styles.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/assets/styles.css)
- [header.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/header/header.ts)
- [header.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/header/header.html)
- [footer.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/footer/footer.ts)
- [footer.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/footer/footer.html)
- [homepage.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/homepage/homepage.ts)
- [homepage.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/homepage/homepage.html)
- [homepage.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/homepage/homepage.css)
- [courseview-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.ts)
- [courseview-level.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.html)
- [courseview-level.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.css)
- [lessonpage.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/lessonpage/lessonpage.ts)
- [lessonpage.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/lessonpage/lessonpage.html)
- [lessonpage.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/lessonpage/lessonpage.css)

---

## 3. Kiến thức Frontend áp dụng (Góc nhìn Phỏng vấn)

1. **Nested `<!DOCTYPE html>` trong Component Template:** Angular render component vào bên trong `<app-root>` của `index.html`. Đặt thêm `<html>/<head>/<script>` vào template con khiến trình duyệt tái chạy Tailwind CDN và ghi đè `tailwind.config` toàn cục; tách riêng token vào `assets/main.js` + `index.html` giữ hệ thống styling nhất quán.
2. **Imperative DOM vs Declarative Angular State:** Thay vì dùng `document.querySelectorAll('.lesson')` để tính `maxHeight` thủ công (dễ hỏng khi danh sách bị lọc bởi Search), dùng `*ngIf="currentLessonId === lesson.id"` giúp UI luôn đồng bộ với state tìm kiếm.
3. **Graceful Degradation (Fallback dữ liệu trang chủ):** Khối lộ trình `#roadmap` ưu tiên lấy Level thật từ `LevelService.getByCourse`, nhưng vẫn có cấu trúc mẫu mặc định nếu API chưa trả dữ liệu hoặc người dùng chưa đăng nhập.
