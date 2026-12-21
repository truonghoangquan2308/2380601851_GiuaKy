# Bản đồ Figma → Source code (Website giảng viên)

Cập nhật: 21/12/2026 (lần 4: bổ sung lỗi đăng nhập 01a, ngừng ca 06b, ngừng đề 03d, xóa bộ lọc 03b).

## 1. Nguồn thiết kế

- Figma web giảng viên: Figma MCP gói Starter đã hết hạn mức sau 3 frame (Design System, 01, 02), nên không đọc tiếp qua MCP.
- Thay vào đó dùng **43 ảnh PNG 1440×1024 do người dùng xuất từ Figma** (`docs/figma-export/`, tương ứng 43 frame web, đủ danh sách frame đã liệt kê qua MCP). Đã xem ảnh của: 01, 02, 03, 03c, 04, 04a, 04b, 04d, 05, 05a, 05b, 05c, 05d, 05e, 06, 06a, 06c, 06d, 07, 07a, Design System và 9 hộp thoại (Xuất bản, Ngừng hoạt động đề, Lọc trạng thái đề, Tìm theo tên/mã, Chọn tệp Word, Thông báo, Kích hoạt ca, Lọc thống kê, Cài đặt đề thi).
- Chưa mở xem từng ảnh (suy ra từ ảnh cùng nhóm): 01a, 01b, 01c, 03a, 03b, 03d, 04c, 05f, 05g, 05h, 06b, các hộp thoại "Ngừng ca thi", "Lọc trạng thái ca thi".
- App sinh viên (Flutter): vẫn chưa làm, ngoài phạm vi task này.

## 2. Ánh xạ frame → code

Đọc = đã xem thiết kế. Làm = đã code. Thử = đã chạy thử trên trình duyệt (http://localhost:5080, 1440px).

| Frame | Màn hình / file | Đọc | Làm | Thử |
|---|---|---|---|---|
| Design System | `wwwroot/css/toeic-lecturer.css` | có | có | có |
| 01, 01b, 01c | `Views/Account/Login.cshtml`, `_LoginLayout.cshtml`, `Login.figma.js` (hiện/ẩn mật khẩu, tài khoản mẫu chỉ ở Development) | 01 | có | có (đăng nhập admin) |
| 01a Lỗi đăng nhập | banner đỏ + viền đỏ trên form (`Login.js`) | có | có | có |
| 02 Tổng quan | `Views/Home/Index.cshtml`, `_LecturerLayout.cshtml` | có | có, **dữ liệu thật** (`StatsAppService.GetDashboard`) | có |
| 03, 03a–03d Quản lý đề thi (cả banner ngừng hoạt động, nút Xóa bộ lọc) | `Views/Exams/Index.cshtml`: thống kê, tìm kiếm, lọc trạng thái (hộp thoại), phân trang, xem/sửa, menu Xuất bản / Ngừng hoạt động | 03, 03c | có | có (xuất bản) |
| 04, 04a–04d Import | `Views/Exams/Import.cshtml` + `Import.js`: chọn/kéo thả tệp, 3 bước, kết quả lỗi/thành công, hộp thoại tệp mẫu | có | có | có (tệp lỗi: 4 lỗi; tệp đúng: 100 câu) |
| 05, 05a–05h Xem trước, chỉnh sửa | `Views/Exams/Detail.cshtml` + `Detail.js`: danh mục câu, Part 5/6/7, công tắc hoán vị, sửa nội dung/đáp án/gợi ý, lưu | 05, 05a–05e | có | có (Part 5, Part 6, sửa và lưu) |
| 06, 06a–06d Ca thi | `Views/ExamSessions/Index.cshtml` + `Index.js`: danh sách, lọc, form, lưu nháp, kích hoạt, ngừng | 06, 06a, 06c, 06d | có | có (lưu nháp, kích hoạt) |
| 07, 07a Thống kê | `Views/Results/Index.cshtml`: bộ lọc, 4 chỉ số, 3 biểu đồ, top 10 câu sai, trạng thái rỗng | có | có | trạng thái rỗng có; **có dữ liệu chưa thử** (chưa có bài làm nào trong DB) |
| 14 hộp thoại | `T.confirm` / `.t-modal` trong layout, Exams, ExamSessions, Import | 9 | có | xuất bản có; còn lại chưa bấm thử |

## 3. Backend đã thêm (TOEIC.Application/Toeic)

`ExamAppService` (danh sách, chi tiết, import DOCX, sửa câu, hoán vị, xuất bản, ngừng), `ExamSessionAppService` (danh sách, lưu nháp, kích hoạt, ngừng, tự đóng ca quá giờ), `StatsAppService` (dashboard, thống kê), `ToeicDocxParser`. Controller MVC gọi trực tiếp các app service này. Không đổi schema DB.

### Quy cách Bộ Tags 2380601851 (tôi tự định nghĩa, cần đối chiếu)

Figma chỉ nói "Bộ Tags 2380601851" nhưng không nêu cú pháp tag. Parser dùng cú pháp sau (đổi tại `ToeicDocxParser.cs` nếu giảng viên có quy cách khác). Mỗi tag một dòng (đoạn văn) trong .docx:

```
[2380601851|P5|Q001|CONTENT] nội dung    [2380601851|P5|Q001|A] ... B, C, D
[2380601851|P5|Q001|ANSWER] B            [2380601851|P5|Q001|HINT] gợi ý
[2380601851|P6|G01|PASSAGE] đoạn văn có (31) ___      [2380601851|P6|Q031|GROUP] G01
[2380601851|P7|G01|DOC1TITLE] tiêu đề   [2380601851|P7|G01|DOC1] nội dung   (DOC2... cho tài liệu thứ 2)
[2380601851|EXAM|TITLE] / CODE / DURATION / SHUFFLEQ / SHUFFLEA
```
Part 5 = câu 1–30, Part 6 = 31–46, Part 7 = 47–100. Lỗi kiểm tra: thiếu nội dung, thiếu lựa chọn, thiếu đáp án, chỗ trống Part 6 không khớp số câu, nội dung trùng, thiếu nhóm/tài liệu, thiếu câu. Có lỗi thì không lưu gì. Hai tệp mẫu sinh bằng `docs/samples/make-samples.js` (đặt ở `wwwroot/samples/`).

## 4. Điểm cần biết

- Thang điểm 495: quy đổi tuyến tính từ số câu đúng (`điểm = đúng/tổng × 495`), xấp xỉ, vì DB chỉ lưu số câu đúng. Thay bằng bảng quy đổi chính thức nếu có.
- Chưa có app sinh viên nên chưa có bài làm; thống kê và dashboard sẽ trống tới khi có dữ liệu.
- `Models/Dashboard/DashboardMockData.cs` không còn được dùng (giữ lại, không xóa).
- Dữ liệu thử còn trong DB: 1 đề (TR-002, đã xuất bản, đã sửa đáp án câu 1 thành C) và 1 ca thi đang hoạt động, tạo khi kiểm thử; 1 đề cũ TR-001 đã đánh dấu xóa mềm.
