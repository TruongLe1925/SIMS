# Phân Chia Công Việc Nhóm 4 Người (Dự án SIMS)

## 1) Mục tiêu chung
Xây dựng và hoàn thiện hệ thống theo đúng tiến độ, mỗi thành viên có phần việc rõ ràng, có đầu ra cụ thể và hỗ trợ chéo khi cần.

## 2) Cơ cấu vai trò

| Thành viên | Vai trò chính | Vai trò phụ |
|---|---|---|
| Thành viên 1 | Nhóm trưởng + Backend | Hỗ trợ tích hợp tổng thể |
| Thành viên 2 | Frontend (Razor Pages/UI) | Hỗ trợ test UI |
| Thành viên 3 | Cơ sở dữ liệu + API tích hợp dữ liệu | Hỗ trợ backend logic |
| Thành viên 4 | Kiểm thử + Tài liệu + Demo | Hỗ trợ UI hoàn thiện |

## 3) Phân chia công việc chi tiết

### Truong
- Lập kế hoạch sprint, chia task, theo dõi tiến độ hằng tuần.
- Thiết kế kiến trúc project, chuẩn hóa cấu trúc thư mục/code.
- Xây dựng nghiệp vụ backend chính (service, validation, authorization).
- Review pull request và merge nhánh.
- Phối hợp xử lý bug blocker.

**Đầu ra:**
- Kế hoạch công việc tuần
- Các module backend cốt lõi
- Biên bản review code

### Bao
- Thiết kế giao diện các trang chính bằng Razor Pages.
- Tạo layout dùng chung, partial components, chuẩn responsive.
- Kết nối UI với backend/API.
- Tối ưu trải nghiệm người dùng, xử lý thông báo lỗi/thành công.

**Đầu ra:**
- Bộ giao diện hoàn chỉnh các màn hình chính
- Code Razor Pages tích hợp dữ liệu
- Checklist UI/UX đã kiểm tra

### Tuan
- Thiết kế lược đồ database (bảng, quan hệ, ràng buộc).
- Tạo migration/seed dữ liệu mẫu.
- Viết truy vấn tối ưu cho các chức năng quan trọng.
- Hỗ trợ backend trong mapping model và xử lý dữ liệu.

**Đầu ra:**
- Tài liệu thiết kế CSDL
- Script migration + seed
- Truy vấn/logic dữ liệu đã tối ưu

### Cuong
- Viết test case theo chức năng (happy path + edge cases).
- Thực hiện kiểm thử tích hợp, ghi nhận lỗi, theo dõi fix.
- Viết tài liệu sử dụng, tài liệu cài đặt, README dự án.
- Chuẩn bị slide/demo và phân công thuyết trình.

**Đầu ra:**
- Bộ test case + báo cáo test
- Danh sách bug và trạng thái xử lý
- README + tài liệu nộp + slide demo

## 4) Tiến độ đề xuất (4 tuần)

| Tuần | Mục tiêu | Người phụ trách chính |
|---|---|---|
| Tuần 1 | Phân tích yêu cầu, thiết kế kiến trúc, thiết kế CSDL, dựng khung UI | TV1, TV2, TV3 |
| Tuần 2 | Phát triển chức năng chính (backend + UI + DB) | TV1, TV2, TV3 |
| Tuần 3 | Hoàn thiện chức năng, tích hợp, kiểm thử vòng 1 | TV1, TV2, TV4 |
| Tuần 4 | Sửa lỗi, tối ưu, hoàn thiện tài liệu, tập demo | Cả nhóm (TV4 điều phối tài liệu/demo) |

## 5) Quy tắc làm việc nhóm
- Mỗi người tạo nhánh riêng: `feature/<ten-chuc-nang>-<ten-thanh-vien>`.
- Tạo Pull Request kèm mô tả trước khi merge.
- Họp nhanh 15–20 phút mỗi ngày/2 ngày để cập nhật tiến độ.
- Task chậm quá 1 ngày phải báo ngay để điều phối hỗ trợ.
- Chốt phiên bản ổn định vào cuối mỗi tuần.

## 6) Tiêu chí đánh giá đóng góp
- Đúng tiến độ task được giao.
- Chất lượng code (ít bug, dễ đọc, đúng chuẩn).
- Mức độ phối hợp với thành viên khác.
- Mức độ chủ động xử lý vấn đề và hỗ trợ nhóm.
