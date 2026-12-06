# Phase 18 Checkpoint — Tự động Nạp Khung 8 Học phần TOEIC (Drive Outline) khi Khởi động Backend

> **Ngày hoàn thành:** 2026-12-06  
> **Mục tiêu:** Đưa logic khởi tạo **3 Chặng × 8 Học phần × 91 Bài học × 162 Phần học × 15 Đề kiểm tra** từ `ToeicDriveOutlineSeeder` vào thẳng luồng `SeedData.SeedSampleSectionsAsync()` khi Backend khởi động, giúp mọi máy mới clone repo về chạy Docker đều tự động có đúng cấu trúc database chuẩn ngay từ lần đầu mà không cần gọi API thủ công.

---

## 1. Những việc đã hoàn thành

### 1.1. Nâng cấp `ToeicDriveOutlineSeeder` hỗ trợ Transaction lồng & Dọn bài mẫu cũ
- Cập nhật [ToeicDriveOutlineSeeder.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/ToeicDriveOutlineSeeder.cs):
  - Kiểm tra `context.Database.CurrentTransaction is null` trước khi gọi `BeginTransactionAsync()` để dùng chung an toàn với Transaction cha của `SendData` (tránh lỗi mở lồng Transaction trong SQL Server/EF Core) mà vẫn giữ nguyên tính độc lập khi Admin gọi qua API.
  - Bổ sung đầy đủ các tên bài mẫu của `SeedSampleSectionsAsync()` phiên bản cũ (`Lesson 1: Giới thiệu lộ trình & Cấu trúc câu`, `Lesson 3`, `Lesson 7..15`…) vào `LegacyGarbageLessonTitles` để máy nào từng chạy bản seed cũ cũng được tự động dọn sạch (Soft Delete) khi nâng cấp.

### 1.2. Tích hợp vào `SeedData` & `Program.cs` (Tự động nạp lúc Backend khởi động)
- Cập nhật [SeedData.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.DAL/Data/SeedData.cs):
  - `SeedSampleSectionsAsync()` đổi chữ ký trả về `Task<bool>` (`true` nếu vừa nạp/nâng cấp dữ liệu, `false` nếu database đã đạt chuẩn).
  - Tự động đảm bảo có 4 tài khoản mặc định (`admin@example.com`, `student1..3`).
  - Kiểm tra bằng `IgnoreQueryFilters()` xem Học phần chuẩn đầu tiên (`Chặng 1 • Ngữ pháp Nền tảng (Ngữ pháp Plus)`) đã tồn tại chưa:
    - **Chưa có (DB mới hoặc DB cũ chưa tách 8 học phần):** Tự động gọi `ToeicDriveOutlineSeeder.SeedAsync(_context)`, mở khóa Học phần 1.1 cho `student1`, gắn 5 Flashcard mẫu vào đúng bài học mới, và tạo đề mẫu 6 câu `TOEIC Mini Test 01 — Khởi động Chặng 1` (nếu DB chưa có `QuestionGroup` nào).
    - **Đã có:** Bỏ qua ngay trong 1 câu truy vấn, không ghi đè hay khôi phục lại các bài Admin đã chỉnh sửa/xóa thủ công về sau.
- Cập nhật [Program.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep/Program.cs):
  - Nhận cờ `seeded` từ `SeedSampleSectionsAsync()`; nếu có nạp mới/nâng cấp dữ liệu thì tự động xóa sạch cache Redis (`courses:`, `levels:`, `tests:`) ngay lúc khởi động.

### 1.3. Bổ sung Integration Test kiểm chứng DB trống
- Tạo [SeedDataIntegrationTests.cs](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_backend/FluentStep.IntegrationTests/Endpoints/SeedDataIntegrationTests.cs): mô phỏng khởi động trên database trống hoàn toàn (EF Core InMemory) → kiểm tra lần 1 tạo đủ `4` User, `1` Course, `8` Levels, `91` Lessons, `162` Sections, `16` Tests (`15` đầu mục + `1` Mini Test mẫu 6 câu), `5` Flashcards; lần 2 gọi lại trả về `false` và không tạo trùng bất kỳ bản ghi nào.

---

## 2. Kết quả kiểm chứng thực tế

| Hạng mục | Kết quả |
|---|---|
| `docker compose up -d --build backend` | Build & khởi động sạch, log ghi nhận `Database đã có cấu trúc 8 học phần TOEIC Prep -> bỏ qua seed` |
| `GET /api/Course/1/details` | Trả về `Khóa học Toeic` • **`8` Levels • `91` Lessons** |
| `dotnet test FluentStep.sln -v minimal` | **29/29 Unit Tests + 6/6 Integration Tests = 35/35 Passed** |

---

## 3. Kiến thức kỹ thuật & Góc nhìn phỏng vấn Fresher

1. **Idempotent Startup Seeding kết hợp `IgnoreQueryFilters()`:** Kiểm tra bản ghi cột mốc bằng `IgnoreQueryFilters()` đảm bảo seeder chỉ chạy ở lần dựng mới/nâng cấp và tôn trọng các thao tác xóa mềm (Soft Delete) về sau của Admin, tránh "hồi sinh" dữ liệu người dùng đã xóa.
2. **Ambient Transaction Sharing trong EF Core:** Khi một phương thức helper (`ToeicDriveOutlineSeeder.SeedAsync`) vừa có thể chạy độc lập qua API Controller, vừa có thể được gọi từ một Transaction lớn hơn (`SendData.SeedSampleSectionsAsync`), kiểm tra `context.Database.CurrentTransaction is null` giúp tái sử dụng code mà không vi phạm giới hạn 1 active transaction trên mỗi `DbConnection`.
3. **Cold-Start Cache Eviction:** Khi Backend vừa migrate/seed lại cấu trúc DB lúc boot, chủ động xóa prefix Redis (`courses:`, `levels:`, `tests:`) ngăn tình trạng instance mới chạy với Redis volume còn giữ dữ liệu cũ từ trước.
