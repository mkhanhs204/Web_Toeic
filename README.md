# Web_Toeic (FluentStep)

Ứng dụng web hỗ trợ học và luyện thi TOEIC / IELTS, được xây dựng theo kiến trúc **ASP.NET Core (.NET 8)** cho Backend và **Angular 20** cho Frontend.

> **Ghi chú phát triển:** Dự án được tiếp tục phát triển bởi **Minh Khánh** từ ngày **1/12/2026**.

---

## Cấu trúc Repository

```text
Web_Toeic/
├── database/                   # SQL Server schema & seed script
│   └── FSA_DB06_init.sql       # Script tạo DB, 16 bảng, khóa ngoại, index & dữ liệu mẫu
├── fluentstep_backend/         # Backend (.NET 8 Web API)
│   ├── FluentStep/             # Web API / Presentation Layer
│   ├── FluentStep.BLL/         # Business Logic Layer
│   ├── FluentStep.DAL/         # Data Access Layer
│   ├── FluentStep.Shared/      # Models, DTOs & Helpers dùng chung
│   └── FluentStep.sln          # Solution file
├── fluentstep_frontend/        # Frontend (Angular)
│   └── FluentStep_FE/          # Mã nguồn ứng dụng Angular
├── docker-compose.yml          # Chạy nhanh SQL Server + Backend + Frontend bằng Docker
└── README.md
```

---

## Công nghệ sử dụng

### Backend (`fluentstep_backend`)
- **Framework:** ASP.NET Core Web API (`.NET 8.0`)
- **ORM & Cơ sở dữ liệu:** Entity Framework Core (`8.0.21`) + SQL Server
- **Xác thực:** JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **API Docs:** Swagger (`Swashbuckle.AspNetCore`)

### Frontend (`fluentstep_frontend/FluentStep_FE`)
- **Framework:** Angular `^20.3.0`
- **Ngôn ngữ:** TypeScript `~5.9.2`
- **Thư viện:** RxJS `~7.8.0`
- **Testing:** Jasmine & Karma

---

## Hướng dẫn chạy dự án (Local)

### Cách 1: Chạy nhanh bằng Docker (Khuyến nghị)
Chỉ cần cài **Docker** (không cần cài Visual Studio, VS Code, .NET SDK, Node.js hay SQL Server):

```bash
docker compose up -d --build
```

Sau khi chạy xong:
- **Frontend (Angular):** http://localhost:4200
- **Backend Swagger UI:** http://localhost:5275/swagger
- **SQL Server:** `localhost,1433` (`sa` / `FluentStep@2026!`, database `FSA_DB06` tự động migrate & seed dữ liệu mẫu)

Dừng hệ thống:
```bash
docker compose down
```

### Cách 2: Chạy thủ công không dùng Docker

#### 1. Chạy Backend
```bash
cd fluentstep_backend
dotnet restore
dotnet run --project FluentStep
```
*(Lưu ý cấu hình chuỗi kết nối SQL Server trong `appsettings.json` trước khi chạy.)*

#### 2. Chạy Frontend
```bash
cd fluentstep_frontend/FluentStep_FE
npm install
npm start
```
Ứng dụng mặc định chạy qua `ng serve` tại `http://localhost:4200`.
