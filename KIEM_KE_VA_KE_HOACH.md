# Kiểm kê và phạm vi hoàn thiện DeliveryHub

Nguồn: ZIP DeliveryHub người dùng gửi. Đã giữ nguyên 11 sơ đồ PlantUML và các README thiết kế.

## Có sẵn trong nguồn
- PricingService: API báo giá, dùng bảng giá mẫu.
- ShipmentService: tạo/tra cứu vận đơn, EF Core + PostgreSQL.
- ApiGateway: YARP reverse proxy.
- Sơ đồ use case, service map, ERD, state machine, 4 sequence, 2 deployment.
- Không có code Identity, Driver, Dispatch, Tracking, POD, Notification độc lập.

## Bổ sung trong bản demo tích hợp
- API quản lý tài xế.
- API xác nhận vận đơn.
- API phân công và nhận/từ chối phân công.
- API cập nhật trạng thái hành trình, tra cứu lịch sử.
- API xác nhận giao hàng và lưu POD metadata.
- API ghi nhận incident và notification log.
- YARP Gateway và frontend demo.

## Chưa hoàn tất / không được coi là đã kiểm thử
- Chưa tách 8 service thành tiến trình và database riêng.
- Chưa tích hợp RabbitMQ, Outbox, processed_events/idempotency.
- Chưa Identity/JWT, role authorization.
- Chưa MinIO và upload ảnh/chữ ký thực.
- Chưa SMS/email provider.
- Chưa có automated tests hoặc xác nhận build trên máy người dùng.
- Chưa có Docker Compose đầy đủ.

## Cần kiểm thử trên máy người dùng
- `dotnet build DeliveryHub.sln`
- Chạy Pricing, Shipment, Gateway.
- Test từng endpoint trong README_TRIEN_KHAI.md.
- Restart ShipmentService và kiểm tra dữ liệu PostgreSQL còn nguyên.

> Lưu ý: sơ đồ mô tả kiến trúc mục tiêu. Prototype demo hiện tập trung vào PricingService, ShipmentService, ApiGateway và frontend; một số thao tác workflow được xử lý bên trong ShipmentService.