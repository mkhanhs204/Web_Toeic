# Tổng hợp Test Suite & Kết quả rà soát Source Code — Web_Toeic (FluentStep)

> Cập nhật: `2026-12-05`  
> Lệnh kiểm chứng: `dotnet build fluentstep_backend\FluentStep.sln --no-incremental --verbosity minimal` (`0 Warnings, 0 Errors`) & `dotnet test fluentstep_backend\FluentStep.sln --no-build --verbosity minimal`  
> Kết quả Backend: **54/54 Passed** (`41` Unit Tests + `13` Integration Tests, `0` Failed, `0` Skipped).

---

## 1. Tổng quan cấu trúc Test hiện có

| Tầng / Project | Framework | Số file | Số test case | Trạng thái |
| :--- | :--- | :---: | :---: | :---: |
| `FluentStep.UnitTests` (Services) | xUnit + Moq | 7 | 30 | 30/30 Pass |
| `FluentStep.UnitTests` (Validators) | xUnit + FluentValidation | 2 | 11 *(gồm 3 InlineData Theory)* | 11/11 Pass |
| `FluentStep.IntegrationTests` (Endpoints) | xUnit + `WebApplicationFactory` + EF InMemory | 2 | 13 | 13/13 Pass |
| `FluentStep_FE` (Frontend) | Angular Testing / Jasmine (`*.spec.ts`) | 34 | 3 *(viết thật ở `study-store.spec.ts`)* + 33 *(scaffold CLI)* | Chưa chạy trong CI |

> CI Pipeline (`.github/workflows/ci.yml`) hiện chạy tự động `dotnet build --configuration Release`, `dotnet test --no-build --configuration Release`, `npm run build` (Angular 20), và kiểm tra build 2 Docker images khi push/PR vào `main`.

---

## 2. Chi tiết 41 Unit Tests (`FluentStep.UnitTests`)

### 2.1. Services (`FluentStep.UnitTests/Services/`)

#### A. `AuthServiceTests.cs` — **9 tests**
Kiểm thử xác thực, mã hóa mật khẩu, Google OAuth 2.0 và vòng đời Refresh Token trên Redis:
1. `RegisterAsync_ShouldCreateStudentAndStoreHashedRefreshToken_WhenEmailIsUnique` — Tạo học viên mới, hash BCrypt, lưu hash Refresh Token vào Redis.
2. `RegisterAsync_ShouldThrowConflictException_WhenEmailAlreadyExists` — Báo `ConflictException` khi trùng email.
3. `LoginAsync_ShouldReturnJwtAndRefreshToken_WhenCredentialsAreValid` — Đăng nhập đúng trả JWT + Refresh Token.
4. `LoginAsync_ShouldThrowUnauthorizedException_WhenPasswordDoesNotMatch` — Sai mật khẩu trả `UnauthorizedException`.
5. `GoogleLoginAsync_ShouldCreateNewGoogleUser_WhenAccountDoesNotExist` — Tạo mới user Google khi chưa có tài khoản.
6. `GoogleLoginAsync_ShouldLinkGoogleId_WhenLocalUserMatchesEmail` — Tự động liên kết `GoogleId` vào tài khoản local cùng email.
7. `RefreshTokenAsync_ShouldRotateTokenAndIssueNewPair_WhenTokenExistsInRedis` — Xoay vòng Refresh Token (xóa key cũ, cấp cặp mới).
8. `RefreshTokenAsync_ShouldThrowUnauthorizedException_WhenTokenExpiredOrRevoked` — Báo `UnauthorizedException` khi token hết hạn hoặc bị thu hồi.
9. `LogoutAsync_ShouldRemoveHashedRefreshTokenKey_WhenTokenProvided` — Thu hồi Refresh Token khỏi Redis khi đăng xuất.

#### B. `UserServiceTests.cs` — **6 tests** *(mới bổ sung)*
Kiểm thử CRUD quản lý người dùng:
1. `CreateAsync_ShouldCreateUserWithHashedPasswordAndDefaultStudentRole_WhenEmailIsUnique` — Trim chuỗi, hash BCrypt, mặc định role `student`.
2. `CreateAsync_ShouldThrowConflictException_WhenEmailAlreadyExists` — Chặn tạo trùng email.
3. `GetByIdAsync_ShouldThrowNotFoundException_WhenUserDoesNotExist` — Báo `NotFoundException` khi ID không tồn tại.
4. `UpdateAsync_ShouldThrowConflictException_WhenNewEmailBelongsToAnotherUser` — Chặn cập nhật sang email của người dùng khác.
5. `UpdateAsync_ShouldUpdateProfileAndKeepExistingPassword_WhenPasswordIsBlank` — Cập nhật tên/email nhưng giữ nguyên `PasswordHash` cũ nếu bỏ trống mật khẩu.
6. `DeleteAsync_ShouldRemoveUserAndSaveChanges_WhenUserExists` — Xóa user và gọi `SaveChangesAsync`.

#### C. `TestResultServiceTests.cs` — **4 tests**
Kiểm thử chấm điểm chuẩn TOEIC, mở khóa chặng học và an toàn Transaction:
1. `SaveTestResultAsync_ShouldScaleToeicScoresAndUnlockNextLevel_WhenCheckpointPassed` — Quy đổi điểm TOEIC (Listening/Reading) và mở khóa Level kế tiếp khi đạt điểm qua chặng.
2. `SaveTestResultAsync_ShouldAllowBlankAnswersAndNotUnlockNextLevel_WhenFailed` — Cho phép bỏ trống đáp án và không mở khóa chặng khi chưa đạt.
3. `SaveTestResultAsync_ShouldRollbackTransaction_WhenSaveChangesThrows` — Rollback transaction khi phát sinh lỗi lưu DB.
4. `SaveTestResultAsync_ShouldThrowNotFoundException_WhenTestDoesNotExist` — Báo `NotFoundException` khi bài thi không tồn tại.

#### D. `AdminContentServicesTests.cs` — **4 tests**
Kiểm thử quản trị nội dung bài học, đề TOEIC nhiều Part và Level:
1. `AddVocabularyAsync_ShouldAddWordAndInvalidateCourseCache` — Thêm từ vựng vào bài học và xóa cache khóa học.
2. `AddVocabularyAsync_ShouldThrowBadRequest_WhenWordMissing` — Báo `BadRequestException` khi thiếu từ vựng.
3. `CreateToeicTestAsync_ShouldBuildMultiPartGroupsWithMediaAndInvalidateCache` — Dựng nhóm câu hỏi TOEIC nhiều Part kèm media và invalidate cache.
4. `LevelCreateAsync_ShouldPersistExplicitTargetScore` — Lưu `TargetScore` của Level khi tạo mới.

#### E. `CourseServiceTests.cs` — **3 tests**
Kiểm thử chiến lược Cache-Aside và Cache Invalidation trên Redis:
1. `GetAllAsync_ShouldReturnCachedCoursesWithoutHittingDatabase_OnCacheHit` — Cache Hit trả trực tiếp từ Redis, không query DB.
2. `GetAllAsync_ShouldQueryRepositoryAndPopulateCache_OnCacheMiss` — Cache Miss query DB rồi nạp lại vào Redis.
3. `CreateAsync_ShouldSaveCourseAndInvalidateCourseCaches` — Tạo khóa học mới và xóa cache liên quan.

#### F. `UserProgressServiceTests.cs` — **3 tests**
Kiểm thử logic tiến độ học bài:
1. `UpdateProgressAsync_ShouldAutoCompleteAt100_WhenProgressReaches80Percent` — Đạt >= 80% tự động hoàn thành ở mức 100%.
2. `UpdateProgressAsync_ShouldUpdateExistingRecordWithoutCompleting_WhenUnder80Percent` — Dưới 80% chỉ cập nhật tiến độ, chưa đánh dấu hoàn thành.
3. `CompleteSectionAsync_ShouldThrowNotFoundException_WhenProgressRecordMissing` — Báo `NotFoundException` khi chưa có bản ghi tiến độ.

#### G. `StatsServiceTests.cs` — **1 test** *(mới bổ sung)*
1. `GetDashboardStatsAsync_ShouldAggregateAllRepositoryCounts` — Tổng hợp số lượng Courses, Lessons, Non-Admin Users và Tests.

---

### 2.2. Validators (`FluentStep.UnitTests/Validators/`)

#### A. `AuthValidatorsTests.cs` — **6 test runs** *(3 `[Fact]` + 1 `[Theory]` với 3 `[InlineData]`)*
1. `RegisterValidator_ShouldPass_WhenAllFieldsAreValid`
2. `RegisterValidator_ShouldFail_WhenInputIsInvalid` (3 bộ dữ liệu: thiếu tên, email sai định dạng, mật khẩu quá ngắn)
3. `LoginValidator_ShouldFail_WhenEmailOrPasswordInvalid`
4. `GoogleAndRefreshValidators_ShouldFail_WhenTokensAreEmpty`

#### B. `DomainValidatorsTests.cs` — **5 tests** *(mới bổ sung)*
1. `UserCreateDtoValidator_ShouldFail_WhenEmailInvalidOrPasswordTooShort`
2. `UserUpdateValidator_ShouldAllowEmptyPassword_WhenUpdatingProfileOnly`
3. `ToeicTestUpsertDtoValidator_ShouldFail_WhenPartNumberOutOfRangeOrNoCorrectAnswer`
4. `ToeicTestUpsertDtoValidator_ShouldPass_WhenValidToeicPayload`
5. `ProgressUpdateAndTestResultValidators_ShouldFail_WhenIdsAreNonPositive`

---

## 3. Chi tiết 13 Integration Tests (`FluentStep.IntegrationTests`)

Chạy full ASP.NET Core HTTP pipeline qua `CustomWebApplicationFactory` (EF Core InMemory + `InMemoryTestCacheService` + `FakeGoogleTokenVerifier` + seed sẵn `admin@fluentstep.test` và 1 khóa học TOEIC mẫu).

### A. `AuthAndCourseEndpointsTests.cs` — **5 tests**
1. `RegisterRefreshAndLogout_ShouldCompleteFullTokenLifecycle` — Luồng khép kín: `Register (200)` → `Refresh (200, xoay token)` → `Dùng lại token cũ (401)` → `Logout (200)` → `Refresh sau logout (401)`.
2. `GoogleLogin_ShouldReturnTokens_WhenValidIdTokenProvided` — Đăng nhập Google hợp lệ trả `200` + JWT/Refresh Token.
3. `GoogleLogin_ShouldReturn401ApiResponse_WhenInvalidIdTokenProvided` — Google token sai trả `401` theo format `ApiResponse`.
4. `Register_ShouldReturn400ValidationError_WhenPayloadInvalid` — Payload sai trả `400` kèm danh sách lỗi FluentValidation.
5. `GetCourseDetails_ShouldReturnSeededCourse_AndReturn404WhenMissing` — `GET /api/course/1/details` (`200`) và ID không tồn tại (`404`).

### B. `MediaAndLearningWorkflowTests.cs` — **8 tests** *(mới bổ sung)*
1. `MediaUpload_ShouldReturn401_WhenUnauthenticated` — Gọi `POST /api/media/upload` không token trả `401 Unauthorized`.
2. `MediaUpload_ShouldReturn403_WhenAuthenticatedAsStudent` — Student gọi upload trả `403 Forbidden`.
3. `MediaUpload_ShouldReturn400_WhenAdminUploadsUnsupportedExtension` — Admin upload `.exe` bị chặn `400 BadRequest`.
4. `MediaUpload_ShouldSucceed_WhenAdminUploadsValidPdf` — Admin upload `.pdf` trả `200 OK` kèm `relativePath` (và tự dọn file tạm sau test).
5. `AdminEndpoints_ShouldReturn403_WhenCalledByStudent_And200_WhenCalledByAdmin` — Xác minh Student bị chặn `403` trên `/api/users`, `/api/stats/dashboard`, `POST /api/course`, còn Admin được phép `200`.
6. `LearningEndpoints_ShouldReturn401_WhenUnauthenticated` — Xác minh `/api/userprogress/update` và `/api/testresults/submit-test-result` yêu cầu đăng nhập (`401`).
7. `UserProgress_ShouldAutoCompleteSection_WhenProgressReaches80Percent` — Student (kèm Bearer token) gọi `POST /api/userprogress/update` (85%) → kiểm tra `GET /api/userprogress/{userId}/course/1` đã đánh dấu hoàn thành.
8. `CreateToeicTestAndSubmitResult_ShouldGradeAndPersistScore` — Admin tạo đề TOEIC Part 5 (`POST /api/test/toeic`) → lấy đề (`GET /api/test/{id}/toeic`) → Student nộp bài (`POST /api/testresults/submit-test-result`) → xác minh điểm quy đổi TOEIC (`GET /api/testresults/{id}` trả `ReadingScore = 495`).

---

## 4. Frontend Tests (`fluentstep_frontend/FluentStep_FE`)

- Có tổng cộng **34 file `*.spec.ts`**, trong đó:
  - **`src/app/study/study-store.spec.ts` (3 test cases thật):** Kiểm thử `StudyStore` gồm luồng ghi danh & chuyển bài tiếp theo, tạo nhiều lượt làm bài độc lập + đếm câu sai/đúng, và lưu trạng thái vào `localStorage`.
  - **33 file còn lại:** Chủ yếu là test scaffold mặc định của Angular CLI (`should create`).

---

## 5. Kết quả rà soát Source Code & Các điểm đã xử lý

1. **[Đã xử lý] Siết phân quyền `[Authorize]` trên toàn bộ Backend Controllers:**
   - Gắn `[Authorize(Roles = Roles.Admin)]` cho `UsersController`, `StatsController`, `LessonBundleController`, các action ghi/xóa/restore của `CourseController`, `LevelController`, `LessonController`, `SectionController`, `TestController` (bao gồm cả `GET /api/test/details/{id}` chứa đáp án đúng dùng cho màn Admin edit).
   - Gắn `[Authorize]` cho `TestResultsController` và `UserProgressController`.
   - Giữ public các endpoint đọc syllabus/khóa học (`GET`) để trang xem trước khóa học của Frontend hoạt động bình thường trước khi đăng nhập; xác nhận `authInterceptor` trên Frontend tự động đính kèm Bearer token cho mọi request sau đăng nhập.
2. **[Đã xử lý] Dọn sạch 8 Compiler Warnings (`CS8618`):**
   - Khởi tạo giá trị mặc định cho các property non-nullable trong `TestUploadDto.cs` và `SectionDto.cs` → toàn bộ solution build **0 Warnings, 0 Errors**.
3. **Điểm có thể tiếp tục cải thiện ở giai đoạn sau:**
   - `CourseController` vẫn inject trực tiếp `SendData` (`DAL.Data`) và `ICacheService` (`DAL.Caching`) cho endpoint seed — có thể chuyển vào tầng `BLL` để chuẩn 3-Tier tuyệt đối.
   - Có thể mở rộng thêm Unit Test riêng cho `SectionService`, `LessonBundleService` và các nhánh Update/Delete của `LessonService`, `LevelService`, `TestService`.
