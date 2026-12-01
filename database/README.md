# Database `FSA_DB06` (Web_Toeic / FluentStep)

Thư mục này chứa script khởi tạo toàn bộ cấu trúc và dữ liệu mẫu cho cơ sở dữ liệu **SQL Server** của hệ thống **Web_Toeic (FluentStep)**:

- [FSA_DB06_init.sql](./FSA_DB06_init.sql): Script SQL đầy đủ gồm `CREATE DATABASE`, **16 bảng**, `PRIMARY KEY`, `FOREIGN KEY`, `INDEX` và dữ liệu mẫu (`seed`).

---

## Sơ đồ quan hệ (ER Diagram)

```mermaid
erDiagram
    Courses ||--o{ Levels : "Course_Id"
    Levels ||--o{ Lessons : "Level_Id"
    Lessons ||--o{ Sections : "Lesson_Id"

    Levels ||--o{ Tests : "LevelId"
    Lessons ||--o{ Tests : "LessonId"
    Tests ||--o{ Questions : "Test_Id"
    Questions ||--o{ Answers : "Question_Id"

    Users ||--o{ TestResults : "User_Id"
    Tests ||--o{ TestResults : "Test_Id"
    TestResults ||--o{ TestAnswers : "Result_Id"
    Questions ||--o{ TestAnswers : "Question_Id"
    Answers ||--o{ TestAnswers : "Answer_Id"

    Users ||--o{ Orders : "UserId"
    Levels ||--o{ Orders : "LevelId"
    Orders ||--o{ CardPayments : "OrderId"

    Users ||--o{ UserLevels : "UserId"
    Levels ||--o{ UserLevels : "LevelId"

    Users ||--o{ UserProgresses : "User_Id"
    Courses ||--o{ UserProgresses : "Course_Id"
    Levels ||--o{ UserProgresses : "Level_Id"
    Lessons ||--o{ UserProgresses : "Lesson_Id"
    Sections ||--o{ UserProgresses : "Section_Id"
```

---

## Danh sách bảng & dữ liệu mẫu

| Nhóm | Bảng | Mô tả | Dữ liệu mẫu |
| :--- | :--- | :--- | :---: |
| **Hệ thống** | `__EFMigrationsHistory` | Lịch sử migration của Entity Framework Core | 1 |
| **Người dùng** | `Users` | Thông tin tài khoản người dùng / quản trị | 4 |
| | `UserLevels` | Cấp độ khóa học mà người dùng đã sở hữu | 0 |
| | `UserProgresses` | Tiến độ học theo khóa / cấp độ / bài học / mục | 0 |
| **Nội dung học** | `Courses` | Danh sách khóa học | 1 |
| | `Levels` | Các cấp độ thuộc khóa học | 3 |
| | `Lessons` | Bài học thuộc từng cấp độ | 15 |
| | `Sections` | Các phần nội dung / lý thuyết / video trong bài học | 23 |
| **Kiểm tra** | `Tests` | Đề thi / bài kiểm tra theo Level hoặc Lesson | 0 |
| | `Questions` | Câu hỏi thuộc đề thi | 0 |
| | `Answers` | Đáp án của từng câu hỏi | 0 |
| | `TestResults` | Kết quả làm bài của người dùng | 0 |
| | `TestAnswers` | Chi tiết câu trả lời của người dùng trong lần thi | 0 |
| **Thanh toán** | `Orders` | Đơn hàng mua khóa học / cấp độ | 0 |
| | `Payments` | Lịch sử giao dịch thanh toán (VNPay, v.v.) | 0 |
| | `CardPayments` | Giao dịch thanh toán qua thẻ | 0 |

---

## Cách sử dụng file script

### 1. Trên SSMS / Azure Data Studio / DBeaver
1. Kết nối tới SQL Server (nếu dùng Docker của dự án: `localhost,1433`, user `sa`, password `FluentStep@2026!`).
2. Mở file [FSA_DB06_init.sql](./FSA_DB06_init.sql) và nhấn **Execute / Run**.
3. Script đã kiểm tra `IF NOT EXISTS` nên chạy lại nhiều lần không bị lỗi trùng bảng hay trùng dữ liệu.

### 2. Chạy trực tiếp vào container Docker qua terminal
```bash
docker cp database/FSA_DB06_init.sql web_toeic_sqlserver:/tmp/FSA_DB06_init.sql
docker exec web_toeic_sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "FluentStep@2026!" -C -i /tmp/FSA_DB06_init.sql
```
