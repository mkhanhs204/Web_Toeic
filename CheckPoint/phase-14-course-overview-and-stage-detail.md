# Phase 14 Checkpoint — Tách Trang Tổng quan Khóa học (3 Chặng + Hướng dẫn Lộ trình) & Trang Chi tiết Chặng

> **Ngày hoàn thành:** 2026-12-05  
> **Mục tiêu:** Chia tách luồng xem khóa học của Học viên thành 2 trang mạch lạc thay vì dồn toàn bộ 91 bài lên một màn hình: (1) Trang Tổng quan Khóa học giới thiệu lộ trình, hướng dẫn 4 bước tự học và trình bày gọn 3 Chặng; (2) Trang Chi tiết Chặng (`/users/viewcourse/:id/stage/:stageNumber`) sắp xếp bài học khoa học theo Học phần chuyên biệt, Lịch theo Tuần/Ngày và Đề kiểm tra của chặng.

---

## 1. Những việc đã hoàn thành

### 1.1. Bổ sung Metadata Hướng dẫn Lộ trình & Đầu ra theo Chặng
- Cập nhật [stage-grouping.util.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/utils/stage-grouping.util.ts) thêm `durationDays` (`35 / 49 / 60` ngày), `audience` (đối tượng phù hợp), `outcomes` (đầu ra sau chặng) và `studyGuide` (chiến thuật học 3 bước riêng cho từng chặng) dùng chung cho cả Trang Tổng quan và Trang Chi tiết Chặng.

### 1.2. Thiết kế lại Trang Tổng quan Khóa học (`/users/viewcourse/:id`)
- Cập nhật [courseview-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.ts) và [courseview-level.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.html):
  - Tối ưu tải dữ liệu bằng 1 lời gọi `GET /api/Course/:id/details` (thay cho nhiều lời gọi `getByLevel` rời rạc).
  - Thêm khối **Giới thiệu & Hướng dẫn Lộ trình tự học 4 bước** kèm thanh mốc mục tiêu `0–300+ → 300–600+ → 600–800+`.
  - Hiển thị **3 thẻ Chặng học** rõ ràng, không đổ dài danh sách bài học: mỗi thẻ gồm mục tiêu điểm, số ngày lộ trình, số học phần/bài học/đề kiểm tra, đối tượng phù hợp, danh sách học phần bên trong (bấm vào từng học phần nhảy thẳng tới học phần đó ở trang chi tiết qua `?moduleId=...`), đầu ra chặng và nút **`Vào chi tiết Chặng X →`**.

### 1.3. Xây dựng Trang Chi tiết Chặng (`/users/viewcourse/:id/stage/:stageNumber`)
- Tạo mới [stage-detail.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/stage-detail/stage-detail.component.ts) và [stage-detail.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/stage-detail/stage-detail.component.html):
  - **Thanh điều hướng & chuyển chặng nhanh:** Breadcrumb về Tổng quan 3 chặng + nút chuyển nhanh giữa `Chặng 1 | Chặng 2 | Chặng 3`.
  - **Thẻ Mục tiêu đầu ra & Chiến thuật học chặng (thu gọn/mở rộng):** Giải thích cụ thể lộ trình học của chính chặng đang chọn.
  - **3 chế độ xem bài học + tìm kiếm nhanh:**
    1. **Theo Học phần chuyên biệt (`modules`):** Bố cục 2 cột — cột trái chọn Học phần (`Ngữ pháp`, `Từ vựng`, `Listening`), cột phải hiển thị danh sách bài theo thứ tự `01 → N`, badge `Day X`, số phần học/Video/PDF, nút **Mục lục** xem trước các Section bên trong, nút **Học bài** và khối **Bài kiểm tra cuối học phần** ở ngay bên dưới.
    2. **Lịch theo Tuần / Ngày (`weekly`):** Tự động gom toàn bộ bài học của chặng thành các khối `Tuần 1 (Ngày 1–7)`, `Tuần 2 (Ngày 8–14)`… đan xen hợp lý các mảng theo đúng PREP Study Plan.
    3. **Đề kiểm tra của Chặng (`tests`):** Liệt kê gọn tất cả Mini Test / Progress Test / Final Test trong chặng kèm nút vào làm bài trực tiếp (`/users/start-test/:testId`).

### 1.4. Đăng ký Route & Đồng bộ điều hướng
- Đăng ký route `viewcourse/:id/stage/:stageNumber` trong [app.routes.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/app.routes.ts).
- Cập nhật [learning-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.html) để thẻ khóa học trên `/learn/courses` hiển thị gọn 3 chặng và bấm vào từng chặng đi thẳng tới trang Chi tiết Chặng.

---

## 2. Kết quả kiểm chứng

| Hạng mục | Kết quả |
|---|---|
| `npm run build` (Angular 20) | Exit `0` (`6.076s`) |
| Karma `study-store.spec.ts` | **3/3 SUCCESS** |

---

## 3. Kiến thức kỹ thuật & Góc nhìn phỏng vấn Fresher

- **Information Architecture & Progressive Disclosure (Hiển thị phân tầng):** Chia màn hình thành *Course Overview (Why & What)* → *Stage Detail (Curriculum & Plan)* → *Lesson Room (Execution)* giúp giảm quá tải nhận thức (cognitive load) cho người học và giảm số lượng DOM node render cùng lúc.
- **Tránh lỗi N+1 HTTP Request trên Frontend:** Chuyển `CourseviewLevel` từ việc gọi `getByLevel(id)` cho từng học phần sang dùng duy nhất `GET /api/Course/:id/details` giúp giảm từ 9 request xuống 1 request (và hưởng trọn lợi ích Redis Cache phía Backend).
- **Deep Linking qua Route Params & Query Params:** Kết hợp `/users/viewcourse/:id/stage/:stageNumber` với `?moduleId=...` giúp người dùng bấm vào một học phần cụ thể ngay ở trang tổng quan là mở đúng học phần đó ở trang chi tiết, đồng thời giữ URL sạch và chia sẻ được.
