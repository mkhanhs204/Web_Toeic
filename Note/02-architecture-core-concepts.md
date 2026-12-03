# Note 02 — Kiến thức Kiến trúc Thực chiến (.NET 8, Redis, OAuth 2.0)

> **Mục đích:** Tổng hợp 6 trụ cột kiến thức kiến trúc quan trọng nhất trong dự án **Web_Toeic (FluentStep)** — giải thích bản chất, cơ chế hoạt động, lỗi thực tế thường gặp và cách trả lời khi **phỏng vấn vị trí Fresher .NET**.

---

## 1. ASP.NET Core Middleware Pipeline (Thứ tự là sống còn!)

### Cơ chế hoạt động (Mô hình "Vỏ củ hành")
Mỗi HTTP Request đi vào server đều phải đi xuyên qua một chuỗi **Middleware** theo đúng thứ tự đăng ký trong `Program.cs`. Khi tới cuối (`Controller`), Response sẽ đi **ngược trở ra** qua từng Middleware đó.

```mermaid
flowchart LR
    REQ["HTTP Request"] --> M1["1. GlobalExceptionMiddleware"]
    M1 --> M2["2. HttpsRedirection"]
    M2 --> M3["3. UseCors"]
    M3 --> M4["4. UseAuthentication (Đọc JWT)"]
    M4 --> M5["5. UseAuthorization (Check Role)"]
    M5 --> CTRL["6. Controller / BLL / DAL"]
    CTRL -.->|"Response / Exception đi ngược ra"| M1
```

### Tại sao thứ tự Middleware lại cực kỳ quan trọng?
1. **`GlobalExceptionMiddleware` phải đặt ĐẦU TIÊN:**
   - Vì nó bọc `try { await _next(context); } catch (Exception ex) { ... }`. Nếu đặt nó ở dưới, các lỗi phát sinh ở Middleware đứng trên sẽ **không bị bắt** và làm rò rỉ stack trace ra client.
2. **`UseCors()` đặt trước `UseAuthentication()` & `UseAuthorization()`:**
   - Trình duyệt gửi request thăm dò `OPTIONS` (CORS Preflight) **không đính kèm JWT Token**. Nếu đặt Auth trước CORS, request `OPTIONS` có thể bị chặn `401` ngay trước khi kịp trả header cho phép origin `http://localhost:4200`.
3. **`UseAuthentication()` BẮT BUỘC đứng trước `UseAuthorization()`:**
   - **Authentication (Xác thực — "Bạn là ai?"):** Đọc header `Authorization: Bearer <token>`, kiểm tra chữ ký + hạn dùng JWT, rồi gán thông tin user vào `HttpContext.User` (Claims).
   - **Authorization (Phân quyền — "Bạn được làm gì?"):** Đọc `HttpContext.User` để kiểm tra `[Authorize(Roles = "admin")]`.
   - **Lỗi thực tế đã gặp trong repo cũ:** `Program.cs` gọi `UseAuthorization()` nhưng **quên gọi `UseAuthentication()`** → `HttpContext.User` luôn rỗng, mọi API có `[Authorize]` đều không nhận diện được người dùng!

---

## 2. Dependency Injection (DI) Lifetimes & Bẫy Captive Dependency

### So sánh 3 vòng đời (Lifetime) trong ASP.NET Core

| Lifetime | Số lượng instance được tạo | Ví dụ trong `Web_Toeic` | Lưu ý quan trọng |
| :--- | :--- | :--- | :--- |
| **`Singleton`** | **1 instance duy nhất** từ lúc app khởi động đến lúc tắt | `IConnectionMultiplexer` (Redis), `ICacheService`, `IOptions<T>` | Phải **Thread-Safe** (nhiều request dùng chung cùng lúc). |
| **`Scoped`** | **1 instance cho mỗi HTTP Request** (tạo khi request vào, hủy khi response ra) | `FsaDbContext`, `IUnitOfWork`, `Repositories`, `BLL Services` | Đảm bảo mọi Repository trong cùng 1 request dùng **chung 1 `DbContext`** để gom giao dịch (Unit of Work). |
| **`Transient`** | **Tạo mới hoàn toàn** mỗi lần có class nào đó yêu cầu inject | Validator nhẹ, helper không giữ trạng thái (stateless) | Tránh dùng cho object nặng (tốn GC thu gom rác). |

### Bẫy kinh điển: Captive Dependency (Rất hay hỏi phỏng vấn!)
- **Tình huống lỗi:** Bạn lỡ inject một service **`Scoped`** (như `FsaDbContext` hoặc `IUserRepository`) vào bên trong một service **`Singleton`** (như `RedisCacheService` hay `BackgroundService`).
- **Hậu quả:**
  - `DbContext` vốn chỉ nên sống trong 1 HTTP Request, nay bị "giam cầm" sống mãi theo `Singleton` suốt vòng đời ứng dụng!
  - Gây **rò rỉ bộ nhớ (Memory Leak)** vì Change Tracker giữ toàn bộ entity trong RAM.
  - Gây **crash ứng dụng (`InvalidOperationException`)** vì `DbContext` **không thread-safe** khi 2 HTTP Request đồng thời truy cập vào cùng 1 instance `DbContext`.
- **Cách phòng tránh & xử lý:**
  - Bật kiểm tra scope (mặc định ASP.NET Core tự bật `ValidateScopes` ở môi trường Development để báo lỗi ngay lúc chạy).
  - Nếu một `Singleton` (hoặc `BackgroundService`) thực sự cần dùng `Scoped` service → inject `IServiceScopeFactory` và tự mở `using var scope = _scopeFactory.CreateScope();` cho từng lần chạy!

---

## 3. Options Pattern (`IOptions<T>`) & Tư duy Fail-Fast

### Vấn đề của cách đọc config cũ (`IConfiguration["..."]`)
Trong code cũ của dự án:
- `Program.cs` đọc `"Jwt:Key"`.
- `AuthService.cs` lại gõ nhầm thành `"JwtSettings:SecretKey"` và fallback sang chuỗi hardcode!
- **Hậu quả:** Sai chính tả tên key config nhưng trình biên dịch không báo lỗi, ứng dụng vẫn chạy âm thầm bằng key giả → **lỗ hổng bảo mật nghiêm trọng**.

### Giải pháp chuẩn đi làm: Options Pattern + Fail-Fast
1. Tạo class cấu hình có kiểu dữ liệu rõ ràng (strongly-typed), ví dụ `JwtOptions`:
   ```csharp
   public class JwtOptions
   {
       public const string SectionName = "Jwt";
       [Required, MinLength(32)] public string Key { get; init; } = string.Empty;
       [Required] public string Issuer { get; init; } = string.Empty;
       [Required] public string Audience { get; init; } = string.Empty;
       [Range(1, 1440)] public int AccessTokenExpirationMinutes { get; init; } = 15;
       [Range(1, 30)] public int RefreshTokenExpirationDays { get; init; } = 7;
   }
   ```
2. Đăng ký kèm **Fail-Fast** lúc khởi động:
   ```csharp
   services.AddOptions<JwtOptions>()
       .BindConfiguration(JwtOptions.SectionName)
       .ValidateDataAnnotations()
       .ValidateOnStart(); // Thiếu config hoặc Key < 32 ký tự -> App dừng báo lỗi NGAY LÚC START!
   ```
3. **Phân biệt 3 interface Options (câu hỏi phỏng vấn hay gặp):**
   - `IOptions<T>`: `Singleton`, đọc 1 lần duy nhất lúc khởi động (nhanh nhất — dùng cho `JwtOptions`, `GoogleAuthOptions`).
   - `IOptionsSnapshot<T>`: `Scoped`, đọc lại giá trị mới nếu file `appsettings.json` thay đổi ở mỗi request mới.
   - `IOptionsMonitor<T>`: `Singleton`, theo dõi thay đổi realtime (có event `OnChange`).

---

## 4. Repository + Unit of Work đúng cách vs Bẫy Generic Repository

### Bẫy "Generic Repository sai cách"
Nhiều tutorial dạy tạo `IGenericRepository<T>` có hàm `IEnumerable<T> GetAll()` rồi ở Service gọi:
```csharp
// ❌ CỰC KỲ CHẬM (Anti-pattern!)
var courses = _courseRepo.GetAll().Where(c => c.ExamType == ExamType.Toeic).Take(10);
```
- **Tại sao chết hiệu năng?** Vì `GetAll()` trả về `IEnumerable<T>` (hoặc gọi `.ToListAsync()` bên trong), nó **kéo toàn bộ hàng trăm nghìn dòng từ SQL Server lên RAM** rồi mới lọc `.Where()` và `.Take(10)` bằng C#!

### Cách làm chuẩn thực tế trong `Web_Toeic`
1. **Repository chuyên biệt theo Domain** (`ICourseRepository`, `ITestRepository`, `IUserRepository`):
   - Viết method rõ ý định nghiệp vụ như `GetPagedPublishedCoursesAsync(ExamType examType, int page, int pageSize)`.
   - Mọi lọc (`Where`), sắp xếp (`OrderBy`), phân trang (`Skip`/`Take`), chọn cột (`Select` projection) và `.AsNoTracking()` đều chạy **ngay trong SQL Server**, chỉ trả về đúng dữ liệu cần thiết!
2. **Unit of Work (`IUnitOfWork`) đảm bảo tính nguyên khối (Atomic / ACID Transaction):**
   - Ví dụ khi học viên **nộp bài thi TOEIC**: hệ thống phải làm 3 việc ghi DB cùng lúc:
     1. `INSERT` 1 dòng vào `TestResults`
     2. `INSERT` 200 dòng vào `TestAnswers`
     3. `UPDATE` mở khóa Chặng tiếp theo trong `UserLevels` (nếu đạt điểm qua bài Checkpoint)
   - Nhờ cả 3 Repository dùng chung 1 `FsaDbContext` thông qua `IUnitOfWork`, ta chỉ cần gọi **1 lần `await _unitOfWork.SaveChangesAsync()`** (hoặc bọc `BeginTransactionAsync()`). Nếu bước 3 bị lỗi → **toàn bộ bước 1 và 2 tự động Rollback**, dữ liệu không bao giờ bị "nửa vời"!

---

## 5. Redis thực chiến — Cache-Aside, Cache Invalidation & Refresh Token

### 5.1. Cache-Aside Pattern (Đọc dữ liệu cực nhanh)
Dữ liệu khóa học (`Course`), danh sách chặng (`Level`), bài học (`Lesson`) có đặc tính **đọc rất nhiều – sửa rất ít (Read-Heavy)** → cực kỳ lý tưởng để cache bằng Redis (lưu trong RAM, độ trễ ~1–2ms thay vì 20–50ms query SQL Server).

```mermaid
sequenceDiagram
    participant API as BLL Service
    participant Redis as Redis Cache (RAM)
    participant DB as SQL Server (Disk)

    API->>Redis: 1. GET "courses:toeic:published"
    alt Cache Hit (Có sẵn trong Redis)
        Redis-->>API: Trả JSON ngay (~1ms)
    else Cache Miss (Chưa có hoặc đã hết TTL)
        Redis-->>API: null
        API->>DB: 2. Query SQL Server (có Index)
        DB-->>API: Danh sách Courses
        API->>Redis: 3. SET "courses:toeic:published" (TTL = 15 phút)
        API-->>API: Trả dữ liệu cho Client
    end
```

### 5.2. Cache Invalidation (Tránh dữ liệu cũ — Stale Data)
- **Nguyên tắc:** Bất cứ khi nào Admin **Create / Update / Delete** một Course, Level hoặc Lesson:
  1. Lưu thay đổi thành công xuống SQL Server trước.
  2. Gọi `_cacheService.RemoveAsync("courses:toeic:published")` để **xóa cache cũ**.
  3. Request đọc tiếp theo sẽ gặp *Cache Miss*, tự tải dữ liệu mới từ SQL và nạp lại vào Redis!
- **Luôn đặt TTL (Time-To-Live):** Dù có xóa chủ động, vẫn luôn gán hạn hết hạn (vd: 15–30 phút) để phòng trường hợp quên xóa hoặc lỗi mạng làm kẹt dữ liệu cũ mãi mãi, đồng thời tránh tràn RAM Redis.

### 5.3. Refresh Token Rotation & Revocation trên Redis
- **Tại sao không để JWT Access Token sống luôn 7 ngày?**
  - JWT là **Stateless** (server không lưu DB để kiểm tra mỗi request). Nếu token sống 7 ngày mà bị lộ, kẻ xấu có thể dùng suốt 7 ngày và bạn **không thể thu hồi (revoke)** ngay khi user bấm Logout!
- **Giải pháp chuẩn đi làm:**
  - **Access Token (JWT):** Sống ngắn (**15 phút**), đính kèm ở mọi API request.
  - **Refresh Token:** Chuỗi ngẫu nhiên bảo mật (`RandomNumberGenerator.GetBytes(64)`), sống dài (**7 ngày**). Backend **hash bằng SHA-256** rồi lưu vào Redis: `Key = "rt:{tokenHash}"`, `Value = "{userId}"`, `TTL = 7 ngày`.
  - **Rotation (Xoay vòng token):** Khi Access Token hết hạn, Frontend gọi `POST /api/auth/refresh` gửi Refresh Token cũ → Backend kiểm tra key tồn tại trên Redis → **Xóa ngay Refresh Token cũ** → cấp **Access Token mới + Refresh Token mới**.
  - **Logout thật sự:** Khi user bấm Logout → Xóa key Refresh Token khỏi Redis → kẻ xấu cầm Refresh Token cũ sẽ bị từ chối `401` ngay lập tức!

---

## 6. Google Login (OAuth 2.0 / OpenID Connect) an toàn

### Sai lầm chết người của người mới
> ❌ Frontend đăng nhập Google xong, lấy `email` từ Google rồi gửi `POST /api/auth/google { "email": "abc@gmail.com" }` lên Backend để Backend cấp JWT!
- **Tại sao nguy hiểm?** Bất kỳ ai dùng Postman cũng có thể giả mạo gửi email của Admin lên endpoint đó và chiếm quyền Admin mà không cần mật khẩu!

### Luồng chuẩn an toàn (ID Token Verification)

```mermaid
sequenceDiagram
    participant FE as Angular Frontend
    participant GG as Google Identity Services
    participant BE as .NET Backend (AuthService)
    participant DB as SQL Server & Redis

    FE->>GG: 1. Người dùng bấm "Sign in with Google"
    GG-->>FE: 2. Trả về Google ID Token (JWT do Google ký bằng Private Key)
    FE->>BE: 3. POST /api/auth/google { idToken }
    BE->>BE: 4. Verify chữ ký & Audience (ClientId) bằng Google.Apis.Auth
    BE->>DB: 5. Tìm User theo GoogleId hoặc Email (chưa có thì tự tạo mới)
    BE->>DB: 6. Lưu Refresh Token (hash) vào Redis
    BE-->>FE: 7. Trả JWT Access Token + Refresh Token của FluentStep
```

- **Điểm chốt hạ:** Backend tự xác thực chữ ký điện tử của Google (`GoogleJsonWebSignature.ValidateAsync(idToken, new ValidationSettings { Audience = [googleClientId] })`). Chỉ khi Google xác nhận token thật, chưa hết hạn và đúng `ClientId` của app mình thì Backend mới tin `sub` (`GoogleId`) và `email` bên trong!

---

## 7. Bộ 6 câu hỏi Phỏng vấn Fresher hay gặp & Gợi ý trả lời nhanh

1. **Hỏi: Phân biệt `UseAuthentication()` và `UseAuthorization()`? Đảo thứ tự có sao không?**
   - *Trả lời:* `UseAuthentication` giải mã token để xác định *người dùng là ai* (`HttpContext.User`), còn `UseAuthorization` dựa vào thông tin đó để kiểm tra *có quyền truy cập endpoint không*. Nếu đảo ngược, bước phân quyền chạy trước khi giải mã token nên `User` bị rỗng và luôn trả `401 Unauthorized`.

2. **Hỏi: Khi nào dùng `Singleton`, `Scoped`, `Transient`? Captive Dependency là gì?**
   - *Trả lời:* `Singleton` dùng chung toàn app (Redis connection), `Scoped` tạo 1 lần mỗi HTTP request (`DbContext`, `UnitOfWork`, Service), `Transient` tạo mới mỗi lần inject. **Captive Dependency** là lỗi inject `Scoped` vào `Singleton`, khiến `DbContext` bị giữ sống suốt đời app gây rò rỉ RAM và lỗi đa luồng.

3. **Hỏi: Tại sao lại dùng `IOptions<T>` thay vì đọc trực tiếp `IConfiguration["Jwt:Key"]`?**
   - *Trả lời:* `IOptions<T>` cung cấp kiểu dữ liệu chặt chẽ (tránh gõ sai tên key string), dễ mock khi Unit Test, và kết hợp `.ValidateDataAnnotations().ValidateOnStart()` để báo lỗi ngay lúc khởi động (Fail-Fast) nếu thiếu secret cấu hình.

4. **Hỏi: Cache-Aside Pattern hoạt động thế nào và xử lý dữ liệu bị cũ (stale data) ra sao?**
   - *Trả lời:* Khi đọc, kiểm tra Redis trước (Hit thì trả ngay, Miss thì đọc DB rồi ghi vào Redis kèm TTL). Để tránh dữ liệu cũ, khi ghi/sửa/xóa DB thành công thì chủ động xóa key cache tương ứng (**Cache Invalidation**) kết hợp TTL làm lớp bảo vệ thứ hai.

5. **Hỏi: JWT là stateless, vậy làm sao thu hồi token khi người dùng bấm Logout?**
   - *Trả lời:* Giữ JWT Access Token sống rất ngắn (10–15 phút) và dùng kèm **Refresh Token** lưu bản hash trên Redis (có TTL 7 ngày). Khi user Logout hoặc bị nghi lộ token, xóa Refresh Token khỏi Redis (và áp dụng Refresh Token Rotation mỗi lần làm mới).

6. **Hỏi: Luồng đăng nhập Google OAuth ở Backend của em đảm bảo bảo mật thế nào?**
   - *Trả lời:* Backend không bao giờ tin email do Frontend tự gửi lên. Frontend chỉ gửi **Google ID Token**, Backend dùng thư viện `Google.Apis.Auth` để xác thực chữ ký công khai của Google, kiểm tra hạn dùng và khớp đúng `ClientId` (Audience) của ứng dụng trước khi tạo/liên kết tài khoản và phát hành JWT nội bộ.
