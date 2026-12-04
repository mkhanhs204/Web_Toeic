# Checkpoint Phase 2 — Nền móng Backend chuẩn 3-Tier (`Shared`, `Middleware`, `Options`, `Auth` & `FluentValidation`)

> **Trạng thái:** Hoàn thành & Build pass (`docker compose build backend` exit code `0`).  
> **Ngày thực hiện:** 2026-12-03

---

## 1. Tóm tắt những việc đã làm

1. **Xây dựng tầng `FluentStep.Shared` thuần túy (`net8.0`):** Gỡ các package EF Core dư thừa khỏi `FluentStep.Shared.csproj`, đưa `FluentStep.Shared` vào `FluentStep.sln`, liên kết từ `DAL`, `BLL`, `API`, và bổ sung đầy đủ `ApiResponse<T>`, `PagedResult<T>`, `PaginationParams`, `Roles`, `CacheKeys`, `ErrorCodes`, `LearningEnums`, và `AppException`.
2. **Xử lý lỗi tập trung với `GlobalExceptionMiddleware`:** Bắt mọi ngoại lệ trong pipeline, phân loại `AppException` (4xx) vs lỗi hệ thống (5xx), log kèm `TraceId`, và trả JSON chuẩn `ApiResponse<object>.Fail(...)`.
3. **Sửa lỗi Auth Pipeline & Secret Config (`JwtOptions` + `UseAuthentication`):**
   - Áp dụng **Options Pattern** (`JwtOptions`, `GoogleAuthOptions`) kèm `ValidateDataAnnotations().ValidateOnStart()` (Fail-Fast).
   - Fix lỗi lệch section (`Jwt` vs `JwtSettings` + secret hardcode) trong `AuthService.cs`.
   - Bổ sung `app.UseAuthentication()` trước `app.UseAuthorization()` trong `Program.cs`.
4. **Làm gọn `Program.cs` bằng `Extensions/` & nâng cấp Swagger:** Tách `ServiceCollectionExtensions`, `AuthExtensions`, `SwaggerExtensions` (thêm nút **Authorize Bearer Token** trên Swagger UI).
5. **Tích hợp `FluentValidation` cho `Auth`:** Cài `FluentValidation` (`11.11.0`) + `FluentValidation.DependencyInjectionExtensions` (`11.11.0`) vào `FluentStep.BLL`, viết `RegisterRequestValidator` & `LoginRequestValidator`, và tạo `ValidationFilter` (`IAsyncActionFilter`) tự động kiểm tra mọi DTO đầu vào.

---

## 2. Chi tiết các file đã tạo mới, chỉnh sửa & xóa

### File tạo mới
- **Tầng `FluentStep.Shared`:**
  - [ApiResponse.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Common/ApiResponse.cs)
  - [PaginationParams.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Common/PaginationParams.cs)
  - [PagedResult.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Common/PagedResult.cs)
  - [Roles.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Constants/Roles.cs)
  - [CacheKeys.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Constants/CacheKeys.cs)
  - [ErrorCodes.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Constants/ErrorCodes.cs)
  - [LearningEnums.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Enums/LearningEnums.cs)
  - [AppException.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/Exceptions/AppException.cs) *(gồm `NotFoundException`, `BadRequestException`, `UnauthorizedException`, `ForbiddenException`, `ConflictException`)*
- **Tầng `FluentStep.BLL`:**
  - [JwtOptions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Options/JwtOptions.cs)
  - [GoogleAuthOptions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Options/GoogleAuthOptions.cs)
  - [AuthValidators.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Validators/AuthValidators.cs)
- **Tầng `FluentStep` (Web API):**
  - [GlobalExceptionMiddleware.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Middlewares/GlobalExceptionMiddleware.cs)
  - [ValidationFilter.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Filters/ValidationFilter.cs)
  - [ServiceCollectionExtensions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Extensions/ServiceCollectionExtensions.cs)
  - [AuthExtensions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Extensions/AuthExtensions.cs)
  - [SwaggerExtensions.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Extensions/SwaggerExtensions.cs)

### File chỉnh sửa
- [FluentStep.sln](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.sln) — Đăng ký `FluentStep.Shared` vào solution.
- [FluentStep.Shared.csproj](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.Shared/FluentStep.Shared.csproj) — Bỏ EF Core packages để giữ `Shared` nhẹ và độc lập.
- [FluentStep.DAL.csproj](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/FluentStep.DAL.csproj) — Thêm reference tới `FluentStep.Shared`.
- [FluentStep.BLL.csproj](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/FluentStep.BLL.csproj) — Thêm `FluentValidation`, `FluentValidation.DependencyInjectionExtensions` và reference tới `FluentStep.Shared`.
- [FluentStep.csproj](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/FluentStep.csproj) — Thêm reference tới `FluentStep.Shared`.
- [IAuthService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/IService/IAuthService.cs), [AuthService.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.BLL/Service/AuthService.cs), [AuthController.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Controllers/AuthController.cs) — Dùng `IOptions<JwtOptions>`, ném `ConflictException`/`UnauthorizedException`, bỏ `try/catch` thủ công ở Controller.
- [Program.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Program.cs) — Rút gọn xuống ~45 dòng, gắn `GlobalExceptionMiddleware` và `app.UseAuthentication()`.

### File đã xóa
- `fluentstep_backend/FluentStep.Shared/Class1.cs`

> **Lưu ý tương thích API ở Phase 2:** `AuthController` tạm thời giữ nguyên format trả về `AuthResponse` ở `200 OK` để Frontend Angular hiện tại vẫn đăng nhập bình thường; việc bọc toàn bộ endpoint trong `ApiResponse<T>` và cập nhật Angular Interceptor sẽ thực hiện đồng bộ ở **Phase 3**.

---

## 3. Code nổi bật trong Phase 2

### Thứ tự Pipeline chuẩn trong `Program.cs`
```csharp
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();

app.UseAuthentication(); // Giải mã JWT -> HttpContext.User
app.UseAuthorization();  // Kiểm tra Role/Policy từ HttpContext.User

app.MapControllers();
```

### Tự động Validate DTO bằng `ValidationFilter` (`IAsyncActionFilter`)
```csharp
var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
if (serviceProvider.GetService(validatorType) is not IValidator validator)
    continue;

var result = await validator.ValidateAsync(
    new ValidationContext<object>(argument),
    context.HttpContext.RequestAborted);

if (!result.IsValid)
{
    var errors = result.Errors.Select(e => e.ErrorMessage).Distinct().ToList();
    throw new BadRequestException("Validation failed", errors);
}
```

---

## 4. Kiến thức mới — Khái niệm & Lý do thiết kế (Ôn tập phỏng vấn)

### 4.1. Tại sao dùng `GlobalExceptionMiddleware` + `AppException` thay vì `try/catch` trong mỗi Controller?
- **Vấn đề cũ:** Mỗi hàm Controller phải lặp lại `try { ... } catch (Exception ex) { return StatusCode(500, ...); }`. Dễ quên `try/catch`, dễ trả format JSON khác nhau giữa các Controller (`{ message }` vs `{ error }`), và có nguy cơ lộ StackTrace DB ra ngoài ở môi trường Production.
- **Giải pháp:** Tầng BLL chỉ việc `throw new NotFoundException(...)` hoặc `ConflictException(...)`. Toàn bộ ngoại lệ chảy ngược lên `GlobalExceptionMiddleware` để **1 nơi duy nhất** log lỗi kèm `TraceId`, ẩn chi tiết nhạy cảm ở Production, và trả về cùng 1 cấu trúc `ApiResponse<object>.Fail(...)`.

### 4.2. Middleware vs Action Filter (Tại sao `GlobalExceptionMiddleware` là Middleware, còn `ValidationFilter` là Filter?)
- **Middleware** chạy ở tầng thấp (HTTP Pipeline), bọc quanh **toàn bộ request** (kể cả lỗi ở `Authentication`, `Routing`, hay trong `Filter`/`Controller`) → lý tưởng để xử lý Exception, Logging, CORS, Auth.
- **Action Filter (`IAsyncActionFilter`)** chạy **bên trong MVC**, ngay sau bước **Model Binding** (khi JSON đã được parse thành object `RegisterRequest`) và ngay trước khi vào hàm Controller → có sẵn `context.ActionArguments` để chạy `FluentValidation` cho từng DTO!

### 4.3. Tại sao chọn `FluentValidation` + `ValidationFilter` thay vì `DataAnnotations` hay `FluentValidation.AspNetCore`?
- **`DataAnnotations` (`[Required]`, `[EmailAddress]`)** bị gắn chặt vào DTO, khó viết luật phức tạp (vd: kiểm tra trùng DB bất đồng bộ, điều kiện chéo giữa 2 field) và khó Unit Test riêng biệt.
- **`FluentValidation` tách rule ra class riêng** (`RegisterRequestValidator`), viết theo chuỗi fluent dễ đọc, hỗ trợ `RuleFor` bất đồng bộ và cực dễ test bằng `TestValidate()`.
- **Không dùng `FluentValidation.AspNetCore` AutoValidation** vì gói này đã ngừng khuyến nghị (deprecated) do không hỗ trợ `ValidateAsync`; tự viết `ValidationFilter` ~30 dòng giúp hỗ trợ đầy đủ `async` và tích hợp thẳng vào `BadRequestException` → `ApiResponse`.

### 4.4. Options Pattern + Fail-Fast (`ValidateDataAnnotations().ValidateOnStart()`)
- Trước đây `AuthService` đọc nhầm `"JwtSettings:SecretKey"` thay vì `"Jwt:Key"` và fallback sang chuỗi hardcode → **lỗi âm thầm (silent failure)**.
- Nhờ `JwtOptions` kết hợp `.ValidateDataAnnotations().ValidateOnStart()`, nếu thiếu `Jwt:Key` hoặc key ngắn hơn 32 ký tự, ứng dụng sẽ **dừng ngay lúc khởi động** và báo rõ lỗi cấu hình — không bao giờ chạy tiếp bằng secret giả.

### 4.5. Extension Methods cho `Program.cs` (Clean Composition Root)
- Thay vì nhét hàng trăm dòng `AddScoped`, `AddSwaggerGen`, `AddJwtBearer` vào `Program.cs`, tách ra thư mục `Extensions/` (`ServiceCollectionExtensions`, `AuthExtensions`, `SwaggerExtensions`) giúp `Program.cs` chỉ còn ~45 dòng đọc như một **mục lục** của hệ thống.

---

## 5. Kết quả kiểm tra (Verification)

| Kiểm tra | Lệnh thực thi | Kết quả |
| :--- | :--- | :---: |
| Restore NuGet (`FluentValidation`) & build 4 project | `docker compose build backend` | Pass (`exit 0`) |
| Kiểm tra cấu trúc thay đổi local | `git status --short` | Sạch sẽ, đúng phạm vi Phase 2 |

---

## 6. Bước tiếp theo (Phase 3)

- Xây `IUnitOfWork` + `IRepository` chuyên biệt trong `FluentStep.DAL/Repositories/` (áp dụng `.AsNoTracking()`, `.Select()` projection, phân trang ở SQL).
- Viết Manual Mappers (`DTO ↔ Entity`) trong `FluentStep.BLL/Mappings/`.
- Refactor toàn bộ các Controller & Service còn lại (gỡ `FsaDbContext` khỏi `CourseController`, chuẩn hóa mọi endpoint trả `ApiResponse<T>`).
- Cập nhật Angular Interceptor để unwrap `ApiResponse<T>`, gắn `authGuard` cho `/users`, và xóa `Validator.cs` cũ.
