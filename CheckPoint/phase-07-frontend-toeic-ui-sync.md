# Checkpoint Frontend UI Sync — Đồng bộ Angular 20 khớp với Backend TOEIC Prep

> **Trạng thái:** Hoàn thành toàn bộ 4 Phase nâng cấp UI Frontend (`FE Phase 1 → FE Phase 4`), build production Angular 20 (`npm run build`) pass với `0` lỗi TypeScript/Template.  
> **Ngày thực hiện:** 2026-12-05

---

## 1. Tóm tắt những việc đã làm

1. **FE Phase 1 — Đồng bộ Models, Services, Sửa Bug `userId` & Header:**
   - Cập nhật [lesson.model.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/models/lesson.model.ts) (thêm `dayNumber`, `skill`, `estimatedMinutes`, interface `LessonVocabulary`), [level.model.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/models/level.model.ts) (`targetScore`, `price?` optional), [test.model.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/models/test.model.ts) (`ToeicTestViewDto`, `QuestionGroupDto`, `ToeicQuestionDto`, `ToeicAnswerDto`), và [test-result.model.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/models/test-result.model.ts) (8 fields chấm điểm TOEIC 5–495/990).
   - Bổ sung `getVocabularies(lessonId)` vào [lesson.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/lesson.service.ts), `getToeicTest(id)` vào [test.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/test.service.ts), và `getById(testResultId)` vào [testresult.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/testresult.service.ts).
   - Sửa lỗi hardcode `userId = 1` trong [start-test.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/start-test/start-test.component.ts) và [viewtestdetail.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/viewtestdetail/viewtestdetail.component.ts) sang đọc từ `AuthService.getCurrentUser()?.id`.
   - Bổ sung route `start-test/:testId` trong [app.routes.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/app.routes.ts) và làm mới [header.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/components/header/header.html) (gỡ `#pricing`, thêm link `TOEIC Roadmap`, hiển thị `avatarUrl`/avatar ký tự đầu và nút `Admin` nếu là admin).

2. **FE Phase 2 — Lộ trình Level & Tab Flashcard Từ vựng:**
   - Cập nhật [courseview-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.ts) và [courseview-level.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.html) đọc `:id` (`courseId`) để gọi `levelService.getByCourse(courseId)` kèm nhãn `Stage` và `Difficulty`.
   - Nâng cấp [lessonpage.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/lessonpage/lessonpage.ts) và [lessonpage.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/lessonpage/lessonpage.html): thêm tab **Vocabularies (Flashcards)** lật 2 mặt Anh–Việt, phát âm qua `audioUrl` / `window.speechSynthesis`, đánh dấu *Cần ôn lại / Đã nhớ*, kèm nhãn `Day`, `Skill`, `EstimatedMinutes` ở sidebar.

3. **FE Phase 3 — Phòng thi TOEIC Part 1–7 (`start-test`):**
   - Nâng cấp [start-test.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/start-test/start-test.component.ts) và [start-test.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/start-test/start-test.component.html) gọi `GET /api/test/{id}/toeic` (fallback tự động về đề phẳng cũ nếu chưa chia `QuestionGroups`).
   - Hỗ trợ tab chuyển từng `Part`, phát `<audio controls>` + ảnh Part 1, bố cục **Split View 2 cột** cho Part 6–7 có `passageContent`, cho phép nộp bài kể cả khi bỏ trống câu (`SelectedAnswerId` nullable), và hiển thị điểm quy đổi `Total / 990`, `Listening / 495`, `Reading / 495` trả về từ server.

4. **FE Phase 4 — Màn hình Kết quả TOEIC 990, Transcript & Giải thích (`viewtestdetail`):**
   - Nâng cấp [viewtestdetail.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/viewtestdetail/viewtestdetail.component.ts) và [viewtestdetail.component.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/viewtestdetail/viewtestdetail.component.html): hiển thị 3 card điểm **Total / 990**, **Listening / 495**, **Reading / 495**, bộ lọc **All / Incorrect / Unanswered**, `<details>` xem **Transcript** & **Reading Passage**, và **Explanation** dưới từng câu hỏi.

---

## 2. Kiểm chứng Build

| Lệnh kiểm tra | Kết quả | Ghi chú |
|---|---|---|
| `npm run build` (`ng build`) | ✅ Exit code `0` | Build bundle Angular 20 hoàn tất trong `10.989s`, `0` lỗi compile (chỉ còn 3 budget/assets warnings sẵn có của repo) |

---

## 3. Ghi chú kỹ thuật (Frontend Architecture)

- **Backward Compatibility (Fallback kép):** Cả `StartTestComponent` và `ViewdetailsTestComponent` đều ưu tiên gọi `GET /api/test/{id}/toeic`, nhưng nếu đề cũ chưa chia `QuestionGroups` vẫn tự fallback về `getDetails(id)` nên không làm hỏng bất kỳ dữ liệu đề cũ nào.
- **Auth State chuẩn hóa:** Mọi thao tác làm bài/nộp bài/xem kết quả nay đều lấy `userId` từ JWT/Auth session qua `AuthService` thay vì hardcode `userId = 1`.
