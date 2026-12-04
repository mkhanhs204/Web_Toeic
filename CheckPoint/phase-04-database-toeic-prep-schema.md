# Checkpoint Phase 4 — Chuẩn hóa Database TOEIC kiểu Prep, Soft Delete & SQL Indexes

> **Trạng thái:** Hoàn thành, Migration chạy sạch lên SQL Server 2022 (`FSA_DB06`), giữ nguyên 100% dữ liệu hiện có, và kiểm chứng API + Execution Plan thành công.  
> **Ngày thực hiện:** 2026-12-03

---

## 1. Tóm tắt những việc đã làm

1. **Chuẩn hóa 14 Entity nghiệp vụ chuẩn flow TOEIC kiểu Prep.vn:**
   - Gỡ bỏ hoàn toàn `Order`, `Payment`, `CardPayment` và cột `Levels.Price`.
   - Thêm các bảng phục vụ flow Prep: `QuestionGroups` (chia Part 1–7, Audio, Ảnh, Đoạn văn, `Transcript`), `LessonVocabularies` (Flashcard từ vựng), `UserLevels` (mở khóa chặng theo tiến độ), và chuẩn hóa `UserSectionProgresses`, `TestResults` (thang điểm Listening/Reading 5–495, Total 10–990), `TestAnswers` (cho phép bỏ trống câu `SelectedAnswerId` nullable + lưu snapshot `IsCorrect`).
   - Áp dụng `AuditableEntity` & `SoftDeletableEntity` (`IsDeleted`, `DeletedAt`, `CreatedAt`, `UpdatedAt` chuẩn UTC).
2. **Tách 14 class `IEntityTypeConfiguration<T>` & thiết kế SQL Indexes:**
   - Rút gọn [FsaDbContext.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/FsaDbContext.cs) dùng `ApplyConfigurationsFromAssembly` + override `SaveChangesAsync` tự động xử lý `UpdatedAt` và chuyển `EntityState.Deleted` thành **Soft Delete**.
   - Áp dụng **Global Query Filter** (`!IsDeleted`) đồng bộ xuyên suốt cha–con.
   - Đánh **25 Non-Clustered / Unique / Filtered / Covering Index** có chủ đích trong `FluentStep.DAL/Configurations/`.
3. **Đồng bộ Repositories, Unit of Work, BLL, Controllers & SeedData:**
   - Bổ sung `ILessonVocabularyRepository` & `IUserLevelRepository` vào `IUnitOfWork`.
   - Bổ sung chấm điểm TOEIC theo thang 5–495 + tự động mở khóa Level tiếp theo khi pass `LevelCheckpoint` trong [TestResultService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/TestResultService.cs).
   - Bổ sung endpoint mới: `GET /api/lesson/{lessonId}/vocabularies` và `GET /api/test/{id}/toeic` (trả đề thi theo nhóm `QuestionGroups`), giữ nguyên tương thích với Frontend hiện tại.
   - Cập nhật [SeedData.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/SeedData.cs) chuẩn lộ trình TOEIC 3 chặng + từ vựng + đề TOEIC Mini Test mẫu đủ Part 1, 3, 5, 7.
4. **Chạy EF Core Migration (`RebuildToeicPrepSchema`) & kiểm chứng SQL Index:**
   - Rà soát và tinh chỉnh migration [20261203111413_RebuildToeicPrepSchema.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Migrations/20261203111413_RebuildToeicPrepSchema.cs) để bảo toàn nguyên vẹn `4 Users`, `1 Course`, `3 Levels`, `15 Lessons`, `23 Sections` hiện có trong `FSA_DB06`.
   - Fix lỗi `web_toeic_redis` unhealthy trong [docker-compose.yml](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/docker-compose.yml) (thiếu truyền biến môi trường `REDIS_PASSWORD` vào container Redis cho `healthcheck`).

---

## 2. Chi tiết các file đã tạo mới, chỉnh sửa & xóa

### File tạo mới
- **DAL Entities & Common (`FluentStep.DAL/Models/`):**
  - `Common/ISoftDeletable.cs`, `Common/AuditableEntity.cs`
  - `LessonVocabulary.cs`, `QuestionGroup.cs`, `UserSectionProgress.cs`
- **DAL Entity Configurations (`FluentStep.DAL/Configurations/` — 14 files):**
  - `UserConfiguration.cs`, `CourseConfiguration.cs`, `LevelConfiguration.cs`, `LessonConfiguration.cs`, `SectionConfiguration.cs`, `LessonVocabularyConfiguration.cs`, `TestConfiguration.cs`, `QuestionGroupConfiguration.cs`, `QuestionConfiguration.cs`, `AnswerConfiguration.cs`, `UserLevelConfiguration.cs`, `UserSectionProgressConfiguration.cs`, `TestResultConfiguration.cs`, `TestAnswerConfiguration.cs`
- **DAL Repositories (`FluentStep.DAL/Repositories/`):**
  - `Interfaces/ILessonVocabularyRepository.cs`, `Interfaces/IUserLevelRepository.cs`
  - `Implementations/LessonVocabularyRepository.cs`, `Implementations/UserLevelRepository.cs`
- **DAL Data & Migrations:**
  - [FsaDbContextFactory.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/FsaDbContextFactory.cs)
  - [20261203111413_RebuildToeicPrepSchema.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Migrations/20261203111413_RebuildToeicPrepSchema.cs) (+ `.Designer.cs`)

### File chỉnh sửa
- `docker-compose.yml` — Truyền `REDIS_PASSWORD` vào `environment` của service `redis` và dùng `REDISCLI_AUTH` trong `healthcheck`.
- Toàn bộ 11 Entity còn lại trong `FluentStep.DAL/Models/`, `FsaDbContext.cs`, `SeedData.cs`, `FsaDbContextModelSnapshot.cs`.
- Toàn bộ Repositories, `UnitOfWork`, BLL DTOs/Mappings/Services/IServices, `ServiceCollectionExtensions.cs`, `LessonController.cs`, `TestController.cs`.

### File đã xóa
- `fluentstep_backend/FluentStep.DAL/Models/Order.cs`
- `fluentstep_backend/FluentStep.DAL/Models/Payment.cs`
- `fluentstep_backend/FluentStep.DAL/Models/CardPayment.cs`
- `fluentstep_backend/FluentStep.DAL/Models/UserProgress.cs`

---

## 3. Code nổi bật trong Phase 4

### 3.1. Tự động Audit UTC & Soft Delete trong `FsaDbContext.SaveChangesAsync`
```csharp
foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
{
    if (entry.State == EntityState.Added) entry.Entity.CreatedAt = utcNow;
    else if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = utcNow;
}

foreach (var entry in ChangeTracker.Entries<ISoftDeletable>())
{
    if (entry.State == EntityState.Deleted)
    {
        entry.State = EntityState.Modified;
        entry.Entity.IsDeleted = true;
        entry.Entity.DeletedAt = utcNow;
    }
}
```

### 3.2. Covering Index (`INCLUDE`) & Filtered Index trong EF Core
```csharp
// Covering Index: chấm điểm 200 câu không cần Key Lookup về bảng gốc Answers
builder.HasIndex(a => a.QuestionId)
    .IncludeProperties(a => new { a.OptionLabel, a.IsCorrect })
    .HasDatabaseName("IX_Answers_QuestionId");

// Filtered Unique Index: chỉ chặn trùng Email ở tài khoản đang hoạt động
builder.HasIndex(u => u.Email)
    .IsUnique()
    .HasFilter("[IsDeleted] = 0")
    .HasDatabaseName("UX_Users_Email_Active");
```

---

## 4. Kiến thức mới — Khái niệm & Lý do thiết kế (Ôn tập phỏng vấn)

### 4.1. Tại sao phải tách `QuestionGroups` thay vì lưu thẳng Audio/Đoạn văn vào `Questions`?
- Trong đề TOEIC Part 3, 4, 6, 7, một đoạn hội thoại hoặc một bài đọc có 3–5 câu hỏi đi kèm.
- Nếu nhét `AudioUrl`, `PassageContent`, `Transcript` vào bảng `Questions` → lặp dữ liệu 3–5 lần (**vi phạm chuẩn 3NF**), tốn dung lượng và khi sửa chính tả phải sửa nhiều dòng. Tách `QuestionGroups` giúp 1 nhóm dùng chung tài nguyên và dễ lọc chế độ **Luyện riêng từng Part (`PartNumber`)**.

### 4.2. Filtered Index (`WHERE IsDeleted = 0` và `WHERE GoogleId IS NOT NULL`)
1. **Với Soft Delete:** Nếu đánh `UNIQUE(Email)` thông thường, khi bạn xóa mềm user `a@gmail.com` (`IsDeleted = 1`), user mới đăng ký lại bằng `a@gmail.com` sẽ bị lỗi trùng khóa! Dùng `HasFilter("[IsDeleted] = 0")` cho phép tồn tại nhiều bản ghi đã xóa nhưng **tại một thời điểm chỉ có tối đa 1 tài khoản active** dùng email đó.
2. **Với cột Nullable (`GoogleId`):** Trong SQL Server, `UNIQUE` thường chỉ cho phép **1 giá trị `NULL` duy nhất**. Nếu có 2 user đăng ký bằng Email (đều có `GoogleId = NULL`) sẽ bị crash ngay nếu không dùng `HasFilter("[GoogleId] IS NOT NULL AND [IsDeleted] = 0")`.

### 4.3. Tại sao bảng mới có 3–4 dòng thì SQL Server vẫn chọn `Clustered Index Scan`? (Điểm cộng lớn khi phỏng vấn!)
- Khi chạy `SET SHOWPLAN_TEXT ON` thực tế trên `FSA_DB06`:
  - `TestResults` (đang trống / khi nhiều dòng) chạy ngay **`Index Seek` trên `IX_TestResults_UserId_SubmittedAt`** và **không cần bước `Sort`** vì B-Tree đã sắp sẵn `SubmittedAt DESC`.
  - `Users` (4 dòng) và `Levels` (3 dòng) lại được **Cost-Based Optimizer** chọn `Clustered Index Scan` vì toàn bộ bảng nằm gọn trong **1 trang dữ liệu (8KB data page)**. Đọc thẳng 1 trang đó tốn **1 I/O**, rẻ hơn việc tra Index Seek rồi **Key Lookup** về bảng gốc (tốn **2 I/O**)! Khi bảng lớn lên hàng nghìn dòng, SQL Server tự chuyển sang `Index Seek`.
  - Khi ép hint `WITH (INDEX(UX_Users_Email_Active))` (kèm `SET QUOTED_IDENTIFIER ON` vì là Filtered Index), SQL Server thực thi `Index Seek` ngay lập tức.

### 4.4. Luôn kiểm tra (Review) file Migration trước khi chạy lên DB!
- Khi dùng `dotnet ef migrations add` trên bảng đổi nhiều tên cột cùng lúc, EF Core có thể **đoán nhầm** tên cột cũ → tạo lệnh `DropColumn` hoặc đổi chéo 2 cột với nhau (làm mất sạch dữ liệu cũ).
- Trong thực tế đi làm, **luôn đọc kỹ file Migration vừa sinh ra** và sửa lại `RenameColumn` / `Sql("UPDATE ...")` trước khi chạy `Database.Migrate()`.

---

## 5. Kết quả kiểm tra thực tế (Verification)

| Kiểm tra | Chi tiết | Kết quả |
| :--- | :--- | :---: |
| Build & chạy 4 container Docker | `sqlserver` (healthy), `redis` (healthy), `backend`, `frontend` | Pass (`Up`) |
| Áp dụng Migration `RebuildToeicPrepSchema` | 15 bảng trong `FSA_DB06`, giữ nguyên `4 Users, 1 Course, 3 Levels, 15 Lessons, 23 Sections` | Pass (`0` mất dữ liệu) |
| Kiểm tra SQL Indexes qua `sys.indexes` | Đủ 25 custom indexes (`IX_*` & `UX_*`, gồm Filtered & Covering) | Pass (`25` indexes) |
| Kiểm tra `SET SHOWPLAN_TEXT ON` | `Index Seek` trên `IX_TestResults_UserId_SubmittedAt`, `UX_Users_Email_Active`, `IX_Levels_CourseId_SortOrder` (không tốn `Sort`) | Pass |
| Test API sống `GET /api/course/1/details` | Trả `success: true`, `Khóa học Toeic`, 3 levels | Pass |
| Test API sống `POST /api/auth/login` | Đăng nhập `admin@example.com` trả JWT token hợp lệ | Pass |

---

## 6. Bước tiếp theo (Phase 5)

- Tích hợp **Redis (`StackExchange.Redis`)** qua `ICacheService` / `RedisCacheService`.
- Cài đặt **Refresh Token Rotation & Revocation** lưu trên Redis (`POST /api/auth/refresh`, `POST /api/auth/logout`).
- Tích hợp **Google Login (OAuth 2.0)** (`POST /api/auth/google` dùng `Google.Apis.Auth` xác thực ID Token) + nút đăng nhập Google trên Angular.
- Áp dụng **Redis Cache-Aside + Cache Invalidation** cho API lấy Course/Level/Test.
