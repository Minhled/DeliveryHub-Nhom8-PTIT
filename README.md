# DeliveryHub – Hệ thống giao nhận và theo dõi đơn hàng

Đồ án học phần **Phát triển phần mềm hướng dịch vụ** – Đề tài 6, Nhóm 8  
Học viện Công nghệ Bưu chính Viễn thông (PTIT), Khoa Công nghệ thông tin 2.

## Thành viên
- Lê Doãn Minh – K23DTCN292
- Trần Duy Vũ Anh – K23DTCN472
- Lớp: D23TXCN06-K
- Giảng viên hướng dẫn: ThS. Nguyễn Minh Tâm

## Tổng quan
DeliveryHub là sản phẩm hướng tới hỗ trợ quy trình giao nhận gồm tạo vận đơn, tính cước, điều phối tài xế, theo dõi hành trình, tra cứu và xử lý giao thất bại/hoàn hàng.

## Kiến trúc mục tiêu
Thiết kế định hướng Microservices với API Gateway và tám miền dịch vụ:
Identity, Shipment, Pricing, Driver, Dispatch, Tracking, Proof of Delivery và Notification.

Công nghệ định hướng: ASP.NET Core 8 Web API, PostgreSQL, RabbitMQ, MinIO, YARP API Gateway, JWT, Docker Compose và frontend HTML/CSS/JavaScript.

## Phân biệt thiết kế và prototype đã kiểm tra
Báo cáo phân biệt kiến trúc mục tiêu với prototype rút gọn. Các bằng chứng hiện có xác nhận quá trình build solution, chạy PricingService và ShipmentService, tính phí, tạo/tra cứu vận đơn, thêm tài xế demo, phân công, cập nhật một số mốc hành trình, xử lý nhánh giao thất bại/hoàn hàng và tình huống PricingService không khả dụng.

Chưa có bằng chứng triển khai đầy đủ tám service độc lập, RabbitMQ/Outbox, JWT, upload POD, Docker Compose toàn hệ thống và nhánh giao thành công DELIVERED. Không xem các nội dung này là chức năng đã kiểm thử.

## Cấu trúc dự kiến
- `src/`: mã nguồn prototype và các thành phần ứng dụng
- `docs/`: báo cáo, sơ đồ thiết kế, hướng dẫn
- `assets/`: ảnh giao diện và minh chứng
- `database/`: script hoặc hướng dẫn dữ liệu (nếu có)

## Chạy thử
Hướng dẫn chạy chi tiết sẽ được cập nhật theo đúng source code được đưa lên repository. Không tự suy diễn lệnh chạy hoặc cấu hình chưa được xác minh.

## Tài liệu
Báo cáo đồ án và các sơ đồ thiết kế được lưu trong repository khi nhóm bổ sung đầy đủ tệp bàn giao.

## Lưu ý bảo mật
Không commit mật khẩu thật, connection string có thông tin xác thực, token, khóa bí mật hoặc dữ liệu cá nhân. Dùng file cấu hình mẫu và biến môi trường.

---
Nhóm 8 – PTIT | 2026