# Checkpoint Phase 10 — Hoàn thiện Thiết kế FluentStep Study (TOEIC, IELTS, Quản trị) & Hệ màu Xanh dương

> **Ngày hoàn thành:** 2026-12-05
> **Phạm vi:** Rà soát toàn bộ phân hệ `src/app/study/` được dựng dở trước đó, chuyển toàn bộ hệ màu chủ đạo từ xanh lá đậm (`#135b54`) sang tông **xanh dương FluentStep** (`#0071F9` / `#005AD0` / `#0A2540` / `#F5F8FC`), và hoàn thiện đầy đủ 5 tiêu chí duyệt bản dựng cho TOEIC, IELTS, Phòng thi/Chữa bài và Studio Quản trị.

---

## 1. Kết quả rà soát phần đã làm trước khi dừng

Trước khi tiếp tục, phân hệ `src/app/study/` đã có bộ khung ban đầu (`study.routes.ts`, `study-shell`, `catalog`, `study-store`, `learning-page`, `exam-page`, `response-input`, `studio-page`, `course-art`, `study.css` + 3 file audio `.wav` mẫu) nhưng còn các điểm dở dang / lỗi cần hoàn thiện:
- Toàn bộ bảng màu trong `study.css` vẫn là xanh lá `#135b54` / nền `#f7f8f5` (chưa chuyển sang tông xanh dương như yêu cầu mới).
- Trang `/program/:program` chưa có danh sách **Đầu ra khóa học**, mục lục rút gọn và nút **Học thử bài đầu**.
- Màn hình **Hôm nay** (`/learn/today`) chưa hiện thứ/ngày, thiếu ngữ cảnh chặng + `Bài X/Y` trên thẻ `Tiếp tục học`, và khối `Ôn lại sau luyện đề` chưa đếm số câu sai (`Chữa X câu`) + chưa mở sẵn bộ lọc `onlyWrong=1`.
- **Phòng học** (`/learn/lesson/:program/:lesson`) thiếu mục `Nội dung mẫu`, nút `Thử lại câu này` trong Luyện nhanh, và sidebar chưa hiện trạng thái `✓` + dòng `◇ Kiểm tra cuối chặng`.
- **Phòng thi & Chữa bài** (`/exam/*`):
  - Trên mobile (`390px`), `display: none` ở tab Reading làm mất vị trí cuộn đoạn đọc khi đổi tab `Đoạn đọc ↔ Câu hỏi`.
  - IELTS Writing chưa chia layout 2 cột cạnh nhau (đề bên trái, trình soạn thảo + bộ đếm từ bên phải) trên desktop.
  - Chưa hỗ trợ `?onlyWrong=1` từ màn hình Hôm nay / Kết quả và chưa cho nghe lại audio Listening ngay trong màn hình Chữa bài.
- **Studio Quản trị** (`/studio/*`):
  - Thiếu badge trạng thái động `Nháp / Đã xuất bản`, thiếu dòng `◇ Kiểm tra cuối chặng` trong cây cấu trúc, thiếu thao tác xóa chặng/bài/câu hỏi và xem trước đề từ Ngân hàng đề.
  - `usage(id)` chưa phản ánh bản nháp, `newQuestion()` có nguy cơ lỗi nếu `allLessons` rỗng, và `chapterId` lỗi type strict khi gán `string | undefined`.

---

## 2. Những cải tiến & hoàn thiện đã thực hiện

1. **Hệ màu Xanh dương FluentStep ([study.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study.css)):**
   - Đổi toàn bộ design tokens sang `--primary: #0071F9`, `--primary-dark: #005AD0`, `--ink: #0A2540`, `--paper: #F5F8FC`, `--line: #DCE6F2`; giữ dấu nhấn tím/indigo `--ielts: #5B3FD9` cho IELTS và badge đúng/sai chuẩn tương phản (`--success: #0F8A5F`, `--danger: #C93545`).
   - Bổ sung `.writing-split` (2 cột cho Writing desktop, xếp dọc trên mobile) và kỹ thuật `clip-path` + `scrollTop` preservation cho mobile Reading tabs (`390px`).
2. **Dữ liệu, Store & Navigation Shell ([catalog.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/catalog.ts), [study-store.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-store.ts), [study-shell.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-shell.ts), [study-shell.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-shell.html)):**
   - Bổ sung `outcomes` (đầu ra khóa học), `content` (nội dung mẫu từng bài), thêm bài học & câu hỏi Part 2 gián tiếp (`indirect`) và mở rộng đoạn văn Part 7.
   - Thêm `lessonContext()` và `wrongQuestionIndexes()` trong `StudyStore`.
   - Hỗ trợ phím `Escape` và click ngoài đóng dropdown tài khoản; đổi chương trình khi đang ở `/learn/course/:program` chuyển thẳng sang lộ trình chương trình mới.
3. **Khu học viên & Phòng học ([learning-page.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.ts), [learning-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.html)):**
   - Hoàn thiện đầy đủ Trang chủ, Trang chương trình (đầu ra + mục lục + học thử), Hôm nay (thứ/ngày, `TOEIC 650 › Chặng · Bài X/Y`, `Chữa X câu`), Lộ trình khóa học (`✓ / ▶ / ○ / ◇` tách riêng bài học và kiểm tra cuối chặng), Phòng học (`Mục tiêu → Nội dung mẫu → Ví dụ → Luyện nhanh có thử lại → Hoàn thành và học tiếp`), Thư viện đề (kèm độ chính xác theo dạng bài & lối tắt chữa câu sai) và Tiến độ.
4. **Phòng thi & Chữa bài ([exam-page.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/exam-page.ts), [exam-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/exam-page.html)):**
   - 2 tab mobile `Đoạn đọc` / `Câu hỏi` lưu & khôi phục chính xác `scrollTop` từng câu.
   - Writing 2 cột (đề cạnh trình soạn thảo + bộ đếm từ); hiển thị rõ `Chưa có điểm giám khảo` cho Writing/Speaking.
   - Chữa bài hỗ trợ `?onlyWrong=1`, phát lại audio Listening kèm transcript, badge đúng/sai có cả chữ và biểu tượng (`✓ Đúng`, `✕ Sai`, `◈ Tự đối chiếu`), và nút `Ôn bài liên quan →` quay lại đúng câu đang chữa.
5. **Quản trị Studio ([studio-page.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/studio-page.ts), [studio-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/studio-page.html)):**
   - Badge động `Nháp · chưa xuất bản` / `✓ Đã xuất bản`, hiển thị `◇ Kiểm tra cuối chặng` trong cây cấu trúc, thêm/xóa/đổi thứ tự chặng & bài & câu hỏi, sửa trường `Nội dung mẫu`, tính `Đang dùng ở` bao gồm cả bản nháp, và xem trước trực tiếp cả khóa/bài/đề.

---

## 3. Kết quả Kiểm chứng Build & Test

- **Frontend Build (`npm run build` / `ng build`):** Pass — exit code `0` (`9.944s`, không lỗi TypeScript/Template).
- **Frontend Unit Tests ([study-store.spec.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study-store.spec.ts) trên Karma `ChromeHeadless`):** **3/3 passed** (đã sửa lỗi typo import pre-existing trong [viewtestdetail.component.spec.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/viewtestdetail/viewtestdetail.component.spec.ts)).
- **Backend `.NET 8` Build & Tests (`dotnet test FluentStep.sln` trong Docker SDK):**
  - `FluentStep.UnitTests`: **29/29 passed** (`0` failed).
  - `FluentStep.IntegrationTests`: **5/5 passed** (`0` failed).
- **Lưu ý kiểm thử trình duyệt trực tiếp:** Chrome remote debugging (`DevToolsActivePort`) chưa bật trên máy host nên kiểm thử bằng mắt trực quan ở `1440px` / `390px` cần bạn mở `http://localhost:4200` (hoặc bật `chrome://inspect/#remote-debugging` nếu muốn mình chụp & duyệt tự động).

---

## 4. Nâng cấp Motion & Visual Polish (Prep / Linear Style — Pure CSS/SVG)

- **Hero Stage Dashboard ([learning-page.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/learning-page.html)):** Thay 2 bìa sách xoay tĩnh bằng khung Dashboard tương tác kính mờ (`stage-card`), vòng tròn tiến độ SVG tự vẽ (`fs-ring-draw`), sóng âm Listening 10 cột (`stage-eq`), thanh kỹ năng tăng mượt (`fs-bar-grow`) và 2 chip nổi chuyển động nhẹ (`Chuỗi tuần 4/5 buổi`, `Sai câu nào → Mở đúng bài ôn đó`).
- **Thẻ minh họa khóa học ([course-art.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/course-art.ts)):** Thiết kế lại hoàn toàn bằng CSS/SVG mềm mại — sóng âm Listening nhảy mượt khi hover cho **TOEIC**, và thanh 4 kỹ năng `L / R / W / S` cùng ánh sáng nền cho **IELTS**.
- **Hệ thống Motion 60fps ([study.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/study.css), [response-input.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/study/response-input.ts)):**
  - Chuyển động vào trang theo tầng (`fs-fade-up`), dropdown `fs-scale-in`, accordion chặng trượt mượt kèm xoay mũi tên `.chev`, nút bấm đàn hồi `spring`, đáp án bật nhẹ `fs-pop`, thanh tiến độ `.fs-progress` chạy mượt, nút nghe audio có sóng âm động `.mini-eq` khi đang phát, và tôn trọng `@media (prefers-reduced-motion: reduce)`.
- **Kiểm chứng sau khi thêm Motion:** `npm run build` pass (exit code `0`, `9.744s`), `study-store.spec.ts` **3/3 passed**.
