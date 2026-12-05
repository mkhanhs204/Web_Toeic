# Checkpoint Admin Sync — Đồng bộ Backend API & Angular Admin Khớp với Giao diện User TOEIC

> **Trạng thái:** Hoàn thành toàn bộ 4 Phase nâng cấp Admin (`Admin Phase 1 → Admin Phase 4`), build Angular 20 (`npm run build`) pass với `0` lỗi; đã bổ sung Unit Tests trong `AdminContentServicesTests.cs` *(sẽ chạy cùng `dotnet test` khi bật Docker Desktop hoặc trên GitHub Actions CI)*.  
> **Ngày thực hiện:** 2026-12-05

---

## 1. Tóm tắt những việc đã làm

1. **Admin Phase 1 — Đồng bộ Level (`TargetScore` thay `Price`) & Course UI:**
   - **Backend:** Bổ sung `TargetScore` vào [LevelResponseDto.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/LevelResponseDto.cs), [LevelUpdateDto.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/LevelUpdateDto.cs), [LevelMappings.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Mappings/LevelMappings.cs) và [LevelService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/LevelService.cs).
   - **Frontend Admin & User:** Cập nhật [addlevel.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/levelmanager/addlevel/addlevel.ts), [addlevel.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/levelmanager/addlevel/addlevel.html), [levellist.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/levelmanager/levellist/levellist.ts) và [levellist.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/levelmanager/levellist/levellist.html) thay hoàn toàn `Price` bằng `TargetScore`, gỡ `pattern="[A-Za-z ]+"` để nhập được tiếng Việt và điểm TOEIC; đồng thời cập nhật [courseview-level.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.html) hiển thị `Target {targetScore}+`.

2. **Admin Phase 2 — Lesson Metadata (`Day / Skill / Minutes`) & CRUD Flashcards Từ vựng:**
   - **Backend:**
     - Mở rộng [ILessonVocabularyRepository.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Repositories/Interfaces/ILessonVocabularyRepository.cs) & [LessonVocabularyRepository.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Repositories/Implementations/LessonVocabularyRepository.cs) (`GetByIdAsync`, `AddAsync`, `Remove`).
     - Mở rộng [LessonDtos.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/LessonDtos.cs) & [CreateLessonBundleDto.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/CreateLessonBundleDto.cs) thêm `DayNumber`, `Skill`, `EstimatedMinutes`, `LessonVocabularyUpsertDto` và danh sách `Vocabularies`.
     - Bổ sung CRUD từ vựng + Cache Invalidation `courses:*` trong [LessonService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/LessonService.cs), [LessonBundleService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/LessonBundleService.cs) và [LessonController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/LessonController.cs) (`POST /api/lesson/{lessonId}/vocabularies`, `PUT /api/lesson/vocabularies/{vocabId}`, `DELETE /api/lesson/vocabularies/{vocabId}`).
   - **Frontend Admin:**
     - Cập nhật [lesson.model.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/models/lesson.model.ts), [lesson-bundle.model.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/models/lesson-bundle.model.ts), [lesson.service.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/core/services/lesson.service.ts).
     - Nâng cấp [addlesson.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/addlesson/addlesson.ts) / `.html` (nhập `DayNumber`, `Skill`, `EstimatedMinutes` và tạo kèm Flashcards).
     - Nâng cấp [lessonlist.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/lessonmanager/lessonlist/lessonlist.ts) / `.html` (sửa inline `DayNumber / Skill / EstimatedMinutes` + nút & Modal **Flashcards** thêm/sửa/xóa từng từ vựng).

3. **Admin Phase 3 — Backend API Tạo/Sửa Đề Thi TOEIC Theo `QuestionGroups`:**
   - Thêm `ToeicTestUpsertDto`, `QuestionGroupUpsertDto`, `ToeicQuestionUpsertDto`, `ToeicAnswerUpsertDto` trong [TestUploadDto.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/TestUploadDto.cs), bổ sung `CourseId/LevelId/LessonId` vào [TestDetailDto.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/DTOs/TestDetailDto.cs) & [TestMappings.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Mappings/TestMappings.cs).
   - Viết validator `ToeicTestUpsertDtoValidator` trong [DomainValidators.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Validators/DomainValidators.cs).
   - Bổ sung `CreateToeicTestAsync`, `UpdateToeicTestAsync` (dùng chung helper `BuildToeicQuestionGroups`) vào [TestService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/TestService.cs) và endpoints `POST /api/test/toeic`, `PUT /api/test/{id}/toeic` trong [TestController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/TestController.cs).

4. **Admin Phase 4 — Frontend Admin TOEIC Group Builder (`testmanager`) & Unit Tests:**
   - Tạo component dùng chung [toeic-group-builder.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/toeic-group-builder/toeic-group-builder.component.ts) / `.html`: thêm/xóa Group theo **Part 1–7**, tự gán `Skill`, nhập `AudioUrl`, `ImageUrl`, `PassageContent`, `Transcript`, `Explanation` từng câu và hỗ trợ **Quick CSV Import vào từng Group**.
   - Tích hợp vào [upload-test-lesson.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/upload-test/upload-test-lesson.ts), [upload-test-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/upload-test/upload-test-level.ts), [edittest.component.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/edittest/edittest.component.ts) và cập nhật [testlist.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/testmanager/testlist/testlist.html) hiển thị cột `Type` & `Questions`.
   - Thêm Unit Tests mới trong [AdminContentServicesTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.UnitTests/Services/AdminContentServicesTests.cs).

---

## 2. Kết quả kiểm chứng

| Hạng mục | Kết quả | Ghi chú |
|---|---|---|
| `npm run build` (`FluentStep_FE`) | ✅ Exit code `0` (`6.370s`) | Build sạch toàn bộ Angular User + Admin mới (`0` lỗi TypeScript/Template) |
| Backend `.NET 8` + `AdminContentServicesTests` | ⏳ Chưa chạy trực tiếp trên máy | Do Docker Desktop đang tắt và máy không cài sẵn `dotnet` CLI; sẽ chạy xác nhận khi bật Docker hoặc khi push lên GitHub Actions CI |
