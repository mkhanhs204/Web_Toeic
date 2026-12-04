# Checkpoint Phase 3 — Repository Pattern, Unit of Work, Manual Mappers & Đồng bộ `ApiResponse<T>`

> **Trạng thái:** Hoàn thành & Build pass cả Backend (.NET 8) lẫn Frontend (Angular 20) (`docker compose build backend frontend` exit code `0`).  
> **Ngày thực hiện:** 2026-12-03

---

## 1. Tóm tắt những việc đã làm

1. **Xây dựng tầng Repository chuyên biệt & Unit of Work trong `FluentStep.DAL`:**
   - Tạo 8 interface & implementation chuyên biệt (`User`, `Course`, `Level`, `Lesson`, `Section`, `Test`, `TestResult`, `UserProgress`) cùng `IUnitOfWork` / `UnitOfWork`.
   - Áp dụng `.AsNoTracking()` cho toàn bộ truy vấn chỉ đọc, `.AsSplitQuery()` cho query lồng nhiều cấp ở `CourseRepository` / `TestRepository`, và viết `GetAttemptStatsByTestIdsAsync` (`GROUP BY`) để **loại bỏ lỗi N+1 query** ở `TestService`.
2. **Tạo Response DTOs, Manual Mappers & Domain Validators trong `FluentStep.BLL`:**
   - Tách toàn bộ Response DTO (`CourseResponseDto`, `CourseDetailsDto`, `LevelResponseDto`, `LessonResponseDto`, `UserResponseDto`, `UserProgressResponseDto`) — chấm dứt việc trả trực tiếp Entity (đặc biệt sửa lỗ hổng trả `Password_Hash` trong `UserService`).
   - Viết 7 lớp Manual Mapping Extensions trong `FluentStep.BLL/Mappings/`.
   - Thay thế `Validator.cs` cũ bằng bộ `FluentValidation` đầy đủ trong `DomainValidators.cs`.
3. **Refactor toàn bộ 11 BLL Services sang `IUnitOfWork`:** Gỡ sạch `FsaDbContext` khỏi tầng `BLL`, ném `NotFoundException` / `BadRequestException` / `ConflictException` / `UnauthorizedException` thay vì `Exception` chung chung.
4. **Chuẩn hóa toàn bộ 11 API Controllers:** Gỡ `FsaDbContext` khỏi `CourseController` & `TestController`, gỡ `try/catch` thừa, sửa namespace bị lồng ở `UsersController` / lệch tên ở `StatsController` & `LessonBundleController`, và bọc toàn bộ phản hồi thành công bằng `ApiResponse<T>.Ok(...)`.
5. **Đồng bộ Frontend (Angular 20):**
   - Cập nhật `authInterceptor` tự động unwrap `{ success, data }` từ `ApiResponse<T>` để các component dùng dữ liệu liền mạch.
   - Chuyển toàn bộ 11 Angular services và 3 testmanager components sang dùng `API_CONFIG.baseUrl` thay vì hardcode `http://localhost:5275/api`.
   - Gắn `authGuard` bảo vệ nhánh `/users` trong `app.routes.ts`.

---

## 2. Chi tiết các file đã tạo mới, chỉnh sửa & xóa

### File tạo mới
- **DAL (`FluentStep.DAL/Repositories/`):**
  - `Interfaces/`: `IUserRepository.cs`, `ICourseRepository.cs`, `ILevelRepository.cs`, `ILessonRepository.cs`, `ISectionRepository.cs`, `ITestRepository.cs`, `ITestResultRepository.cs`, `IUserProgressRepository.cs`, `IUnitOfWork.cs`
  - `Implementations/`: `UserRepository.cs`, `CourseRepository.cs`, `LevelRepository.cs`, `LessonRepository.cs`, `SectionRepository.cs`, `TestRepository.cs`, `TestResultRepository.cs`, `UserProgressRepository.cs`, `UnitOfWork.cs`
- **BLL (`FluentStep.BLL/`):**
  - `DTOs/`: `LevelResponseDto.cs`, `UserProgressResponseDto.cs`
  - `Mappings/`: `CourseMappings.cs`, `LevelMappings.cs`, `LessonMappings.cs`, `SectionMappings.cs`, `UserMappings.cs`, `TestMappings.cs`, `UserProgressMappings.cs`
  - `Validators/`: `DomainValidators.cs`

### File chỉnh sửa
- **BLL:** Toàn bộ `DTOs/` (`CourseDTOs.cs`, `LessonDtos.cs`, `UserUpdate.cs`, `CourseProgressDto.cs`), toàn bộ 11 file trong `IService/` và 11 file trong `Service/`.
- **Web API (`FluentStep/`):** `Extensions/ServiceCollectionExtensions.cs` (đăng ký `Repositories` & `IUnitOfWork`), và toàn bộ 11 Controllers (`Auth`, `Users`, `Course`, `Level`, `Lesson`, `LessonBundle`, `Section`, `Stats`, `Test`, `TestResults`, `UserProgress`).
- **Frontend (`FluentStep_FE/src/app/`):**
  - `core/interceptors/auth.interceptor.ts` (unwrap `ApiResponse<T>`)
  - `app.routes.ts` (gắn `authGuard` cho `/users`)
  - Toàn bộ 11 services trong `core/services/*.service.ts`
  - `admin/pages/testmanager/edittest/edittest.component.ts`, `upload-test/upload-test-lesson.ts`, `upload-test/upload-test-level.ts`, `admin/pages/lessonmanager/addlesson/addlesson.ts`

### File / Thư mục đã xóa
- `fluentstep_backend/FluentStep.BLL/Validate/Validator.cs` *(đã thay hoàn toàn bằng `FluentValidation`)*

---

## 3. Code nổi bật & Tối ưu thực tế trong Phase 3

### 3.1. Giải quyết N+1 Query bằng `GROUP BY` (`TestResultRepository.cs`)
Trước đây `TestService.GetAllAsync()` lấy danh sách `N` bài test rồi lặp `for` gọi `BuildDetailDtoAsync(t.Id)` query `TestResults` từng cái một → tốn `1 + N` lần gọi SQL. Nay gộp về **đúng 1 câu query**:
```csharp
var rows = await _context.TestResults
    .AsNoTracking()
    .Where(r => ids.Contains(r.Test_Id))
    .GroupBy(r => r.Test_Id)
    .Select(g => new TestAttemptStats(
        g.Key,
        g.Count(),
        g.Average(r => (double)r.Score)))
    .ToListAsync(ct);

return rows.ToDictionary(x => x.TestId);
```

### 3.2. Interceptor tự động unwrap `ApiResponse<T>` ở Angular (`auth.interceptor.ts`)
```ts
return next(req).pipe(
  map((event) => {
    if (
      event instanceof HttpResponse &&
      event.body &&
      typeof event.body === 'object' &&
      'success' in event.body &&
      'data' in event.body
    ) {
      return event.clone({ body: (event.body as { data: unknown }).data });
    }
    return event;
  })
);
```

---

## 4. Kiến thức mới — Khái niệm & Lý do thiết kế (Ôn tập phỏng vấn)

### 4.1. Tại sao `.AsNoTracking()` tăng tốc đáng kể cho câu lệnh chỉ đọc?
- Mặc định EF Core bật **Change Tracker**: mỗi entity đọc lên đều bị chụp lại bản sao (snapshot) trong bộ nhớ để theo dõi xem bạn có sửa thuộc tính nào không trước khi gọi `SaveChanges()`.
- Với các API `GET` (chỉ đọc rồi map sang DTO trả JSON), Change Tracker vừa tốn RAM vừa tốn CPU. Thêm `.AsNoTracking()` giúp bỏ qua bước chụp snapshot → truy vấn đọc nhanh hơn đáng kể.
- Ngược lại, khi `Update` hoặc `Delete` cần EF theo dõi thay đổi, ta truyền `asNoTracking: false`.

### 4.2. Lỗi N+1 Query là gì & cách xử lý?
- **N+1 Query:** Bạn chạy **1 query** để lấy danh sách `N` đối tượng cha (`Tests`), sau đó chạy vòng lặp `foreach` và với mỗi phần tử lại gọi thêm **1 query** xuống DB (`TestResults`) → tổng cộng `1 + N` round-trip mạng tới SQL Server!
- **Cách xử lý chuẩn:** Gom toàn bộ `testIds` lại, dùng 1 câu `WHERE Test_Id IN (...) GROUP BY Test_Id` để SQL tính tổng số lượt làm bài & điểm trung bình trong 1 lượt, rồi map bằng `Dictionary<int, TestAttemptStats>` ($O(1)$ lookup trong RAM).

### 4.3. Cartesian Explosion & `.AsSplitQuery()`
- Khi `Include` lồng nhiều tập con `1-nhiều` liên tiếp (`Course -> Levels -> Lessons -> Sections`), câu lệnh `JOIN` mặc định của SQL tạo ra tích Đề-các (nhân chéo số dòng), làm dữ liệu truyền qua mạng phình to gấp bội.
- `.AsSplitQuery()` bảo EF Core tách thành các câu `SELECT` riêng theo từng tầng rồi ghép lại trong RAM, tránh phình dữ liệu mạng.

### 4.4. Tại sao không bao giờ được trả Entity thẳng ra Controller (DTO vs Entity)?
1. **Bảo mật dữ liệu:** Thực tế ở repo cũ, `UsersController.GetAll()` từng trả thẳng Entity `User` chứa cả `Password_Hash` ra API! Dùng `UserResponseDto` loại bỏ hoàn toàn trường nhạy cảm này.
2. **Tránh vòng lặp JSON (Circular Reference):** Entity có Navigation Property 2 chiều (`Course -> Levels -> Course`) dễ gây lỗi `JsonException` khi serialize.
3. **Tách biệt tiến hóa DB và API:** Đổi tên cột DB không làm gãy contract JSON của Frontend.

### 4.5. Manual Mapping Extensions vs AutoMapper (Góc nhìn đi làm hiện nay)
- Dự án dùng **Manual Mapping** (`entity.ToResponseDto()`) thay vì AutoMapper vì: **compile-time safety** (đổi tên property mà quên map là compiler báo lỗi đỏ ngay), hiệu năng tối đa (không dùng Reflection lúc runtime), debug `F12` nhảy thẳng tới code mapping, và không phụ thuộc thư viện ngoài.

---

## 5. Kết quả kiểm tra (Verification)

| Kiểm tra | Lệnh thực thi | Kết quả |
| :--- | :--- | :---: |
| Không còn `FsaDbContext` trong `Controllers` & `BLL` | PowerShell `Select-String` | Pass (`0` kết quả) |
| Không còn hardcode `5275` ngoài `api.config.ts` | PowerShell `Select-String` | Pass (`0` kết quả) |
| Build Backend (.NET 8 Release publish) | `docker compose build backend` | Pass (`exit 0`) |
| Build Frontend (Angular 20 production build) | `docker compose build frontend` | Pass (`exit 0`) |

---

## 6. Bước tiếp theo (Phase 4)

- Thiết kế lại 14 bảng DB chuẩn flow học & luyện thi TOEIC kiểu **Prep.vn** (`QuestionGroups`, `LessonVocabularies`, `UserLevels`, `UserSectionProgresses`, `TestResults` thang điểm 10–990...).
- Tách `IEntityTypeConfiguration<T>`, triển khai **Soft Delete + Global Query Filter**, đánh toàn bộ **SQL Indexes** (Unique Filtered, Composite, Covering `INCLUDE`).
- Tạo Migration sạch, Seed dữ liệu TOEIC mẫu và kiểm chứng hiệu năng bằng **Actual Execution Plan** (`Index Seek` vs `Table Scan`).
