# DeliveryHub – Hệ thống giao nhận và theo dõi đơn hàng

Đồ án học phần **Phát triển phần mềm hướng dịch vụ** – Đề tài 6, Nhóm 8, PTIT.

## Thành viên
- Lê Doãn Minh – K23DTCN292
- Trần Duy Vũ Anh – K23DTCN472
- Lớp: D23TXCN06-K
- Giảng viên hướng dẫn: ThS. Nguyễn Minh Tâm

## Nội dung hiện có trên repository
- `src/PricingService/`: REST API báo giá, bảng giá mẫu.
- `src/ShipmentService/`: REST API vận đơn và workflow demo, EF Core + PostgreSQL.
- `src/ApiGateway/`: YARP Gateway định tuyến đến PricingService và ShipmentService.
- `frontend/index.html`: giao diện demo tạo vận đơn, tra cứu, tài xế và cập nhật hành trình.
- `Phát Triển Phần Mềm Hướng Dịch Vụ_ ThS. Nguyễn Minh Tâm/`: 11 sơ đồ PlantUML gồm Use Case, kiến trúc, service map, ERD, state machine, sequence và deployment.
- `docs/README_TRIEN_KHAI.md`: hướng dẫn chạy prototype.
- `KIEM_KE_VA_KE_HOACH.md`: kiểm kê phạm vi triển khai và phần chưa hoàn thiện.

## Kiến trúc mục tiêu và prototype
Thiết kế định hướng Microservices gồm API Gateway và tám miền dịch vụ nghiệp vụ: Identity, Shipment, Pricing, Driver, Dispatch, Tracking, Proof of Delivery và Notification.

Repository hiện chứa prototype tích hợp với PricingService, ShipmentService, ApiGateway và frontend. Một số thao tác điều phối/tài xế/tracking/POD metadata được thực hiện qua WorkflowController bên trong ShipmentService. Không xem các phần này là tám microservices độc lập.

Chưa có bằng chứng triển khai đầy đủ RabbitMQ/Outbox, JWT, MinIO upload ảnh/chữ ký, SMS/email provider hoặc Docker Compose toàn hệ thống. Xem `KIEM_KE_VA_KE_HOACH.md` và báo cáo đồ án để biết giới hạn kiểm thử.

## Chạy demo (Windows / PowerShell)
1. Cài .NET 8 SDK và PostgreSQL.
2. Cập nhật chuỗi kết nối trong `src/ShipmentService/appsettings.json`, dùng mật khẩu cục bộ; không commit mật khẩu thật.
3. Tại thư mục gốc chạy PricingService:
   `dotnet run --project src/PricingService/PricingService.csproj --urls http://localhost:5001`
4. Mở terminal khác và chạy ShipmentService:
   `dotnet run --project src/ShipmentService/ShipmentService.csproj --urls http://localhost:5002`
5. Mở terminal khác và chạy API Gateway:
   `dotnet run --project src/ApiGateway/ApiGateway.csproj --urls http://localhost:5000`
6. Chạy frontend bằng `python -m http.server 5500 --directory frontend`, sau đó truy cập `http://localhost:5500`.

Swagger:
- http://localhost:5001/swagger
- http://localhost:5002/swagger

## Bảo mật
- Connection string mẫu dùng placeholder `CHANGE_ME`.
- Không commit mật khẩu, token, secret, hoặc dữ liệu cá nhân thật.
- CORS mở cho demo local không phải cấu hình triển khai production.

---
Nhóm 8 – PTIT | DeliveryHub