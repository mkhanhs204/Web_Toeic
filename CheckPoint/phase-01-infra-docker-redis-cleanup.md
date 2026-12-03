# Checkpoint Phase 1 — Hạ tầng Docker + Redis, Quản lý Secrets & Dọn dẹp Codebase

> **Trạng thái:** Hoàn thành & Build pass (`docker compose build backend frontend` exit code `0`).  
> **Ngày thực hiện:** 2026-12-03

---

## 1. Tóm tắt những việc đã làm

1. **Cập nhật quy trình làm việc cá nhân:** Bỏ bước tách nhánh `feature/*`, làm trực tiếp trên local để chủ dự án kiểm tra trước khi commit/merge vào `main`, đồng thời bổ sung quy ước lưu `checkpoint/` sau mỗi Phase.
2. **Nâng cấp hạ tầng Docker Compose:** Bổ sung dịch vụ **Redis 7** (`redis:7-alpine`) kèm volume lưu trữ dữ liệu (`redis_data`) và `healthcheck`, cấu hình `backend` chờ cả `sqlserver` và `redis` thực sự sẵn sàng (`service_healthy`).
3. **Chuẩn hóa quản lý Secrets & Git:** Tạo `.gitignore`, `.env.example` (mẫu public), `.env` (chứa secret local, bị Git bỏ qua), đồng thời gỡ bỏ secret hardcode (`Jwt:Key`, `VNPay`, mật khẩu SQL) khỏi `appsettings.json` và `docker-compose.yml`.
4. **Loại bỏ luồng Thanh toán (Payment / VNPay) & Code mẫu dư thừa:** Xóa controller, library, service và màn hình thanh toán; cập nhật màn hình chọn Level (`CourseviewLevel`) chuyển sang học tự do.
5. **Chuẩn hóa tên file C#:** Xóa khoảng trắng thừa trước dấu chấm ở 8 file Controller và Service.

---

## 2. Chi tiết các file đã tạo mới, chỉnh sửa, đổi tên & xóa

### File tạo mới
- [.gitignore](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/.gitignore) — Chặn commit `.env`, `appsettings.Development.json`, `bin/`, `obj/`, `.vs/`, `node_modules/`, `dist/`.
- [.env.example](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/.env.example) — File mẫu biến môi trường an toàn để đưa lên Git.
- `.env` *(nằm ở root dự án, đã được `.gitignore` ẩn khỏi Git)* — Lưu cấu hình thật cho môi trường local (`SQL_SA_PASSWORD`, `REDIS_PASSWORD`, `JWT_KEY`, ...).

### File chỉnh sửa
- [AGENTS.md](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/AGENTS.md) — Cập nhật quy trình Git local → `main` và bổ sung quy tắc `checkpoint/`.
- [docker-compose.yml](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/docker-compose.yml) — Thêm service `redis`, volume `redis_data`, `healthcheck` cho Redis, và chuyển toàn bộ mật khẩu/connection string/JWT sang đọc từ biến `.env`.
- [appsettings.json](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/appsettings.json) — Gỡ section `VNPay`, xóa `Jwt:Key` và `ConnectionStrings:DefaultConnection` hardcode, thêm khung `ConnectionStrings:Redis` và `GoogleAuth:ClientId`.
- [FluentStep.http](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/FluentStep.http) — Đổi request thử mẫu từ `/weatherforecast/` sang `/api/course`.
- [courseview-level.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.ts) & [courseview-level.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/users/courseview-level/courseview-level.html) — Gỡ bỏ `PaymentService`, logic kiểm tra mua/thanh toán VNPay; thay bằng nút **Start Learning** mở trực tiếp trang bài học.

### File đổi tên (xóa khoảng trắng thừa trước `.cs`)
- `FluentStep/Controllers/`: `AuthController.cs`, `LessonBundleController.cs`, `LessonController.cs`, `LevelController.cs`, `StatsController.cs`
- `FluentStep.BLL/Service/`: `LessonBundleService.cs`, `LevelService.cs`, `StatsService.cs`

### File / Thư mục đã xóa
- **Backend:**
  - `fluentstep_backend/FluentStep/Controllers/PaymentController.cs`
  - `fluentstep_backend/FluentStep/Helper/VnPayLibrary.cs`
  - `fluentstep_backend/FluentStep.DAL/Helper/VnPayLibrary.cs`
  - `fluentstep_backend/FluentStep/WeatherForecast.cs`
  - `fluentstep_backend/FluentStep/Controllers/WeatherForecastController.cs`
- **Frontend:**
  - `fluentstep_frontend/FluentStep_FE/src/app/core/services/payment.service.ts`
  - `fluentstep_frontend/FluentStep_FE/src/app/users/card-payment/`
  - `fluentstep_frontend/FluentStep_FE/src/app/users/payment-success/`

> **Ghi chú về 3 bảng `Orders`, `Payments`, `CardPayments` trong `FluentStep.DAL`:** Tạm giữ lại trong `FsaDbContext` ở Phase 1 để không làm lệch `FsaDbContextModelSnapshot` trước khi ta làm mới toàn bộ Schema & Migration ở **Phase 4**.

---

## 3. Code mới & Cấu hình nổi bật trong Phase 1

### Cấu hình Redis 7 với AOF Persistence & Healthcheck (`docker-compose.yml`)
```yaml
  redis:
    image: redis:7-alpine
    container_name: web_toeic_redis
    command: ["redis-server", "--appendonly", "yes", "--requirepass", "${REDIS_PASSWORD}"]
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data
    healthcheck:
      test: ["CMD-SHELL", "redis-cli -a \"$$REDIS_PASSWORD\" ping | grep PONG"]
      interval: 10s
      timeout: 5s
      retries: 5
      start_period: 5s
```

### Quy tắc escape `$$` trong `docker-compose.yml`
- `${REDIS_PASSWORD}` *(1 dấu `$`)*: Docker Compose thay biến từ file `.env` trên máy host **trước khi** tạo container.
- `$$REDIS_PASSWORD` *(2 dấu `$`)*: Docker Compose chuyển thành `$REDIS_PASSWORD` để shell **bên trong container** tự đọc biến môi trường lúc chạy `healthcheck`.

---

## 4. Kiến thức mới — Khái niệm & Lý do thiết kế (Ôn tập phỏng vấn)

### 4.1. `depends_on` mặc định vs `condition: service_healthy`
- **Khái niệm:** `depends_on: - sqlserver` mặc định chỉ chờ container **đã được tạo (started)** chứ **chưa chắc phần mềm SQL Server bên trong đã khởi động xong và sẵn sàng nhận kết nối**.
- **Tại sao phải dùng `healthcheck` + `condition: service_healthy`?** SQL Server mất 15–25 giây để khởi tạo engine. Nếu Backend chạy ngay lúc container SQL mới start, hàm `dbContext.Database.Migrate()` trong `Program.cs` sẽ ném exception và làm crash container Backend. Dùng `service_healthy` giúp Docker đợi lệnh `sqlcmd` và `redis-cli ping` trả về thành công rồi mới khởi chạy Backend.

### 4.2. Docker Networking (Tại sao trong Docker dùng `sqlserver,1433` và `redis:6379` chứ không dùng `localhost`?)
- **Bản chất:** Trong Docker Compose, mỗi container là một máy ảo thu nhỏ có `localhost` riêng. Nếu Backend dùng `localhost:1433`, nó sẽ tự tìm SQL Server **bên trong chính container Backend** và báo lỗi kết nối!
- **Giải pháp:** Docker Compose tự tạo một Bridge Network nội bộ kèm DNS. Tên service trong `docker-compose.yml` (`sqlserver`, `redis`) chính là **hostname nội bộ** để các container gọi lẫn nhau (`Server=sqlserver,1433`, `redis:6379`). Trong khi đó `ports: "1433:1433"` chỉ dùng để **máy host bên ngoài** (SSMS, `dotnet run` trên Windows) kết nối vào container.

### 4.3. Redis Persistence (`--appendonly yes` / AOF) & `abortConnect=false`
- **AOF (Append-Only File):** Mặc định Redis lưu dữ liệu trên RAM (tốc độ cực nhanh nhưng tắt container là mất). Khi bật `--appendonly yes` kết hợp volume `redis_data:/data`, Redis ghi lại nhật ký các lệnh ghi xuống đĩa. Nhờ vậy khi restart container, **Refresh Token của người dùng không bị mất trắng**.
- **`abortConnect=false` trong Connection String:** Nếu Redis tạm thời chưa phản hồi ở mili-giây đầu tiên khi `StackExchange.Redis` khởi tạo, app sẽ tự thử kết nối lại ở background thay vì crash toàn bộ Web API.

### 4.4. Quản lý Secrets: `.env`, `.env.example`, `.gitignore` & `appsettings.json`
- **Nguyên tắc:** Không bao giờ commit mật khẩu DB, JWT Secret Key, hay OAuth Client Secret lên Git (dù là repo cá nhân — vì đây là câu hỏi bảo mật cơ bản khi đi làm).
- **Cách tổ chức chuẩn:**
  - `appsettings.json`: Chỉ giữ khung cấu trúc key (giá trị rỗng hoặc mặc định không nhạy cảm).
  - `.env.example`: Liệt kê các biến môi trường cần thiết để người khác (hoặc chính mình trên máy mới) clone về biết cần điền gì.
  - `.env`: Chứa giá trị thật khi chạy local/Docker và **luôn nằm trong `.gitignore`**.
  - Lưu ý với ASP.NET Core: Biến môi trường dùng **2 dấu gạch dưới `__`** để đại diện cho dấu phân cấp `:` trong JSON (ví dụ `Jwt__Key` trong Docker tương đương `"Jwt": { "Key": "..." }` trong `appsettings.json`).

---

## 5. Kết quả kiểm tra (Verification)

| Kiểm tra | Lệnh thực thi | Kết quả |
| :--- | :--- | :---: |
| Validate cú pháp `docker-compose.yml` & `.env` | `docker compose config -q` | Pass (`exit 0`) |
| Build Backend (.NET 8 Release publish) | `docker compose build backend` | Pass (`exit 0`) |
| Build Frontend (Angular 20 production build) | `docker compose build frontend` | Pass (`exit 0`) |
| Kiểm tra `.env` không bị Git track | `git status --short` | Pass (`.env` đã bị ignore) |

---

## 6. Lưu ý nhỏ cho lần chạy local (ngoài Docker) & Bước tiếp theo

- Nếu bạn chạy `dotnet run` trực tiếp từ Visual Studio (không qua Docker), hãy dùng **User Secrets** (chuột phải project `FluentStep` → *Manage User Secrets*) để lưu `ConnectionStrings:DefaultConnection`, `ConnectionStrings:Redis` và `Jwt:Key`, vì `appsettings.json` hiện đã để trống các giá trị nhạy cảm này.
- **Làm sạch Git Repo:** Đã chạy `git rm --cached` cho 269 file build/IDE trước đây lỡ commit lên Git (`fluentstep_backend/.vs/`, `bin/`, `obj/`, `FluentStep.csproj.user`, `appsettings.Development.json`) — file vẫn được giữ nguyên trên máy local và từ nay được `.gitignore` bỏ qua.
- **Bước tiếp theo (Phase 2):** Xây nền móng Backend chuẩn 3-Tier (`FluentStep.Shared`, `GlobalExceptionMiddleware`, `Extensions/` cho `Program.cs`, `JwtOptions`, fix `app.UseAuthentication()`, Swagger Bearer Token, và `FluentValidation`).
