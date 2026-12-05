# Phase 17 Checkpoint — Sửa lỗi CSS lệch khung, đồng bộ Font Tiếng Việt (`Be Vietnam Pro`) & Nâng cấp Giao diện Admin

> **Ngày hoàn thành:** 2026-12-05  
> **Nguyên nhân gốc được phát hiện từ ảnh chụp màn hình:**
> 1. File `dashboard.css` và `admin-layout.css` chứa rule reset toàn cục `* { margin: 0; padding: 0; }`. Khi Angular biên dịch với ViewEncapsulation (`[_ngcontent-xxx]`), rule này có specificity đè ngang và xóa sạch toàn bộ utility class `p-5`, `mt-6`, `space-y-*` của Tailwind CDN — làm chữ bên trong 4 thẻ Upload dính sát viền và `BƯỚC 1..4` bị cắt mép.
> 2. Nhiều file CSS cũ trong Admin hardcode `font-family: 'Segoe UI'` gây lệch nét dấu tiếng Việt so với bộ font **`Be Vietnam Pro`** đã nạp sẵn trong `index.html`.
> 3. Topbar cũ hiển thị chuông thông báo giả (`3`) cùng tên cứng `Admin User`, còn 4 thẻ KPI Dashboard dùng tiếng Anh lẫn lộn với tiếng Việt.

---

## 1. Những việc đã hoàn thành

- **Sửa lỗi CSS & đồng bộ Shell Admin:**
  - Làm sạch [admin-layout.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/admin-layout/admin-layout.css) (xóa `* { margin: 0; padding: 0; }` và hơn 490 dòng CSS thừa cũ, hết luôn cảnh báo vượt budget `4 kB` khi build Angular).
  - Thiết kế lại [sidebar.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/shared/sidebar/sidebar.css) và [sidebar.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/shared/sidebar/sidebar.html) theo tone Deep Navy (`#0A2540`) + Electric Blue (`#0071F9`) đồng bộ thương hiệu FluentStep, phân nhóm rõ `Tổng quan`, `Quy trình Upload` và `Quản lý hệ thống`.
- **Nâng cấp Topbar Admin:**
  - Cập nhật [topbar.ts](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/shared/topbar/topbar.ts), [topbar.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/shared/topbar/topbar.html) và [topbar.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/shared/topbar/topbar.css): bỏ chuông thông báo giả `3`, hiển thị tiêu đề trang tiếng Việt động theo route hiện tại, nút `Xem trang Học viên ↗` và avatar + tên thật của Admin đang đăng nhập.
- **Thiết kế lại Admin Dashboard:**
  - Xóa hoàn toàn `* { margin: 0; padding: 0; }` trong [dashboard.css](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/dashboard/dashboard.css).
  - Làm mới [dashboard.html](file:///d:/Project/Web_Toeic_Ielts/Web_Toeic/fluentstep_frontend/FluentStep_FE/src/app/admin/pages/dashboard/dashboard.html): Banner tổng quan có nút nhanh `Upload Video ngay` / `Upload PDF`, 4 thẻ KPI đồng bộ tiếng Việt (`Học viên`, `Khóa học`, `Bài học`, `Đề kiểm tra`), và 4 thẻ Upload tách bước có padding `p-6` thoáng đều, căn lề chuẩn, không dính mép.
- **Đồng bộ font `Be Vietnam Pro` cho 7 file CSS trang Admin cũ:** `addcourse.css`, `addlesson.css`, `lessonlist.css`, `addlevel.css`, `levellist.css`, `adduser.css`, `userlist.css`.

---

## 2. Kết quả kiểm chứng

| Hạng mục | Kết quả |
|---|---|
| `npm run build` (Angular 20) | Exit `0` (`6.82s`), không còn cảnh báo `admin-layout.css exceeded maximum budget` |
| Karma `study-store.spec.ts` | **3/3 SUCCESS** |
