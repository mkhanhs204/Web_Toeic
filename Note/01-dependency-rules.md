# Note 01 — Luật phụ thuộc giữa các Project (Dependency Rules)

> **Mục đích:** Ghi chú kiến thức cốt lõi về cách phân tầng và kiểm soát chiều phụ thuộc trong kiến trúc **3-Tier (.NET 8)** của dự án **Web_Toeic (FluentStep)** — dùng để ôn tập và trả lời phỏng vấn vị trí **Fresher .NET**.

---

## 1. Sơ đồ chiều phụ thuộc (Dependency Graph)

Nguyên tắc vàng: **Chiều phụ thuộc luôn đi MỘT CHIỀU từ ngoài vào trong (hoặc từ trên xuống dưới), tuyệt đối KHÔNG tạo vòng lặp (Circular Dependency).**

```mermaid
flowchart TD
    API["FluentStep (Web API / Presentation)"]
    BLL["FluentStep.BLL (Business Logic)"]
    DAL["FluentStep.DAL (Data Access & Redis)"]
    SHARED["FluentStep.Shared (Common / Enums / Exceptions)"]

    UT["FluentStep.UnitTests"]
    IT["FluentStep.IntegrationTests"]

    API --> BLL
    API -.->|"Chỉ dùng ở Program.cs / Extensions (Composition Root)"| DAL
    API --> SHARED

    BLL --> DAL
    BLL --> SHARED

    DAL --> SHARED

    UT --> BLL
    UT --> SHARED
    IT --> API
```

---

## 2. Bảng Luật phụ thuộc (Dependency Rules)

| Project | Được phép Reference tới | TUYỆT ĐỐI KHÔNG Reference tới / Không làm |
| :--- | :--- | :--- |
| **`FluentStep.Shared`** | *(Không reference project nào)* | `DAL`, `BLL`, `API` |
| **`FluentStep.DAL`** | `FluentStep.Shared` | `BLL`, `API` |
| **`FluentStep.BLL`** | `FluentStep.DAL`, `FluentStep.Shared` | `API` |
| **`FluentStep` (API)** | `FluentStep.BLL`, `FluentStep.DAL` *(chỉ để đăng ký DI trong `Extensions/`)*, `FluentStep.Shared` | **CẤM** `Controller` inject hoặc `using FsaDbContext` trực tiếp |
| **`FluentStep.UnitTests`** | `FluentStep.BLL`, `FluentStep.Shared` *(+ `DAL` models/interfaces để tạo mock data)* | Không kết nối SQL Server / Redis thật |
| **`FluentStep.IntegrationTests`** | `FluentStep` (API) | Không bỏ qua Middleware/Auth pipeline (test end-to-end qua `WebApplicationFactory<Program>`) |

---

## 3. Giải thích TẠI SAO lại thiết kế như vậy?

### 3.1. Tại sao `FluentStep.Shared` không được reference bất kỳ project nào?
- **Bản chất:** `Shared` đóng vai trò là **"ngôn ngữ chung"** (`ApiResponse<T>`, `PagedResult<T>`, `AppException`, `ExamType`, `Roles`, `CacheKeys`) mà mọi tầng khác đều cần dùng.
- **Nếu vi phạm sẽ ra sao?** Nếu `Shared` lại reference ngược về `DAL` hoặc `BLL`, mà `DAL`/`BLL` đang reference `Shared` → xảy ra **Circular Dependency (Vòng lặp phụ thuộc)** → trình biên dịch C# (`dotnet build`) báo lỗi ngay lập tức vì không biết phải build project nào trước!
- **Lợi ích:** Giữ `Shared` siêu nhẹ, không phụ thuộc EF Core hay ASP.NET Core, không bao giờ gây phình thư viện cho các tầng khác.

---

### 3.2. Tại sao `FluentStep.DAL` chỉ được biết `Shared`, KHÔNG được biết `BLL` hay `API`?
- **Bản chất (Single Responsibility Principle — chữ S trong SOLID):** Tầng `DAL` chỉ có đúng 1 nhiệm vụ: **giao tiếp với hạ tầng lưu trữ** (SQL Server qua EF Core + Redis Cache).
- **Nếu vi phạm sẽ ra sao?**
  - Nếu `DAL` chứa logic nghiệp vụ (như chấm điểm TOEIC hay kiểm tra quyền), bạn sẽ không thể tái sử dụng query đó ở nơi khác mà không kéo theo luật nghiệp vụ cố định.
  - Nếu `DAL` phụ thuộc `API` (ví dụ đọc `HttpContext` bên trong `Repository`), thì khi bạn muốn chạy `SeedData`, viết Console Tool import đề TOEIC, hoặc chạy Background Job đều sẽ **chết cứng** vì không có HTTP Request!

---

### 3.3. Tại sao `FluentStep.BLL` KHÔNG được reference `FluentStep` (API)?
- **Bản chất:** Logic nghiệp vụ (tính điểm TOEIC 5–495, mở khóa Level khi hoàn thành Lesson, tạo tài khoản Google) là **trái tim của hệ thống**, nó **không nên biết** mình đang được gọi qua REST API, gRPC, GraphQL hay Background Worker.
- **Nếu vi phạm sẽ ra sao?**
  - Nếu `AuthService` trả về `IActionResult` (`Ok(...)`, `BadRequest(...)`) của ASP.NET Core thì tầng BLL bị trói chặt vào HTTP Framework → khó tái sử dụng và cực khó viết Unit Test.
- **Cách làm đúng:** BLL chỉ nhận **DTO**, xử lý nghiệp vụ, và trả về **DTO** (hoặc `throw` Custom Exception trong `Shared` như `NotFoundException`, `ConflictException`). Việc chuyển đổi sang HTTP `404`/`409` là việc của `GlobalExceptionMiddleware` ở tầng `API`.

---

### 3.4. Tại sao `FluentStep` (API) được reference `DAL`, nhưng `Controller` lại CẤM gọi `FsaDbContext`?
Đây là câu hỏi **cực kỳ thực tế** mà nhiều Fresher bị nhầm lẫn khi phỏng vấn!
- **Khái niệm "Composition Root":** Trong ASP.NET Core, project khởi chạy (`FluentStep` — cụ thể là `Program.cs` và thư mục `Extensions/`) đóng vai trò là **Composition Root** — nơi duy nhất "lắp ráp" các mảnh ghép lại với nhau vào DI Container:
  ```csharp
  // Chỉ được phép làm ở Extensions/ServiceCollectionExtensions.cs
  services.AddDbContext<FsaDbContext>(...);
  services.AddScoped<IUnitOfWork, UnitOfWork>();
  services.AddScoped<ICacheService, RedisCacheService>();
  ```
  Muốn đăng ký được `FsaDbContext` và `UnitOfWork`, project `FluentStep` bắt buộc phải có reference tới `FluentStep.DAL`.
- **Nhưng tại sao `Controller` lại bị CẤM gọi `FsaDbContext`?**
  - Nếu `Controller` gọi thẳng `FsaDbContext` *(như lỗi cũ ở `CourseController` và `PaymentController`)*:
    1. **Bypass toàn bộ lớp bảo vệ ở BLL:** bỏ qua FluentValidation, bỏ qua luật nghiệp vụ, bỏ qua **Redis Cache / Cache Invalidation** → dữ liệu giữa DB và Redis bị lệch nhau!
    2. **Trùng lặp code (Code Duplication):** cùng một câu query lấy Course phải viết ở nhiều nơi; khi đổi schema DB phải đi sửa khắp các Controller.
    3. **Không thể Unit Test:** không mock được logic nghiệp vụ tách biệt với DB.
  - **Tóm lại:** `Program.cs / Extensions` biết `DAL` để **nối dây điện (DI wiring)**, còn `Controller` chỉ được nói chuyện với `IService` của `BLL`.

---

### 3.5. Tại sao `FluentStep.UnitTests` KHÔNG được chạm SQL Server hay Redis thật?
- Unit Test phải tuân theo nguyên tắc **F.I.R.S.T**:
  - **F — Fast (Nhanh):** Chạy hàng trăm test chỉ trong 1–2 giây. Nếu chạm DB/Redis thật, test sẽ chậm và phụ thuộc mạng.
  - **I — Isolated (Độc lập):** Test hàm chấm điểm TOEIC chỉ nên fail khi **thuật toán chấm điểm sai**, chứ không phải fail vì container SQL Server chưa bật hay dữ liệu bảng bị thay đổi!
  - **R — Repeatable (Lặp lại y hệt):** Chạy trên máy bạn, máy đồng nghiệp hay GitHub Actions CI đều cho cùng một kết quả.
- **Cách đạt được:** Nhờ `Service` ở BLL chỉ phụ thuộc interface (`IUnitOfWork`, `ICacheService`), trong Unit Test ta dùng **Moq** để giả lập dữ liệu trả về mà không cần DB/Redis thật.

---

### 3.6. Tại sao `FluentStep.IntegrationTests` lại reference trực tiếp `FluentStep` (API)?
- Unit Test chứng minh **từng bánh răng hoạt động đúng**, nhưng chưa chứng minh **các bánh răng lắp vào nhau có khớp không** (ví dụ: bạn quên `app.UseAuthentication()` trong `Program.cs`, viết sai route `[HttpGet]`, quên đăng ký DI cho 1 Service, hay câu LINQ dịch sang SQL bị lỗi!).
- Integration Test dùng `WebApplicationFactory<Program>` để khởi động toàn bộ ứng dụng web trong bộ nhớ, gửi HTTP Request thật đi xuyên qua **Middleware → Auth → Validation → Controller → BLL → Repository → DB** để kiểm chứng toàn bộ luồng.

---

## 4. Góc nhìn nâng cao: 3-Tier vs Clean Architecture (Điểm cộng phỏng vấn!)

Trong buổi phỏng vấn Fresher, đôi khi anh/chị phỏng vấn sẽ hỏi sâu thêm:
> *"Ở kiến trúc 3-Tier hiện tại của em, `BLL` đang reference `DAL`. Vậy nó khác gì với Clean Architecture?"*

**Cách trả lời thể hiện tư duy vững chắc:**
- **Trong 3-Tier (dự án hiện tại):** `BLL` reference `DAL` (chứa Entities + Interfaces `IRepository`). Nhờ đó cấu trúc gọn, ít phải lặp lại lớp model, phù hợp quy mô dự án và rất phổ biến ở doanh nghiệp.
- **Tinh thần chữ D (Dependency Inversion) vẫn được áp dụng:** Thay vì `Service` khởi tạo cứng `new CourseRepository()` hoặc gọi trực tiếp `FsaDbContext`, `Service` chỉ phụ thuộc vào **abstraction** (`IUnitOfWork`, `ICourseRepository`, `ICacheService`) được tiêm qua Constructor (DI). Nhờ vậy vẫn **mock được để viết Unit Test** và dễ thay thế cài đặt Caching (VD: từ Redis sang MemoryCache).
- **Trong Clean Architecture (mở rộng sau này):** Ta đảo ngược mũi tên phụ thuộc — đưa `Entities` vào `Domain`, đưa `IRepository` vào `Application` (BLL), còn `Infrastructure` (DAL: EF Core, SQL Server, Redis) sẽ **reference ngược vào `Application`**. Đánh đổi là nhiều tầng/mapping hơn nhưng lõi nghiệp vụ hoàn toàn tách khỏi EF Core.

---

## 5. Bộ 4 câu hỏi phỏng vấn Fresher hay gặp & Gợi ý trả lời nhanh

1. **Hỏi: Vì sao em không gọi thẳng `DbContext` trong Controller cho nhanh?**
   - *Trả lời:* Gọi thẳng làm Controller phình to (Fat Controller), vi phạm nguyên tắc tách trách nhiệm (SRP), dễ bỏ sót Validation, Business Rules và Redis Cache Invalidation, đồng thời rất khó tái sử dụng logic và không viết được Unit Test bằng Mock.
2. **Hỏi: Nếu `Project A` cần dùng class của `Project B`, và `Project B` cũng cần `Project A` thì xử lý thế nào?**
   - *Trả lời:* Không bao giờ để hai project reference chéo nhau vì sẽ lỗi Circular Dependency. Cách xử lý chuẩn là tách các thành phần dùng chung (DTO/Enum/Interface/Exception) ra một project cấp thấp hơn như `FluentStep.Shared` để cả A và B cùng trỏ tới.
3. **Hỏi: `FluentStep` (Web API) có reference tới `DAL`, vậy có bị coi là vi phạm 3-Tier không?**
   - *Trả lời:* Không, nếu ta giới hạn chặt: `Web API` chỉ dùng `DAL` tại **Composition Root** (`Program.cs` / `ServiceCollectionExtensions`) để đăng ký Dependency Injection (`AddDbContext`, `AddScoped<IUnitOfWork, UnitOfWork>`). Toàn bộ `Controllers` tuyệt đối không được gọi `DbContext` hay `Repository` trực tiếp.
4. **Hỏi: Làm sao kiểm chứng kiến trúc phân tầng của em thực sự có lợi?**
   - *Trả lời:* Thể hiện rõ nhất ở 3 điểm: (1) Em có thể viết **Unit Test bằng xUnit + Moq** cho các Service nghiệp vụ (Auth, chấm điểm TOEIC) mà không cần bật SQL Server/Redis; (2) Em đổi cơ chế lưu trữ hoặc thêm **Redis Cache-Aside** mà không phải sửa Controller; (3) Đổi format lỗi tập trung chỉ cần sửa 1 chỗ ở `GlobalExceptionMiddleware`.
