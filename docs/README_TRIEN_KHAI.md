# DeliveryHub – bản demo tích hợp mở rộng

## Phạm vi bản này
- Giữ PricingService và ShipmentService.
- ShipmentService tiếp tục lưu vận đơn trong PostgreSQL `DeliveryHubDB`.
- Bổ sung các bảng Drivers, Assignments, TrackingEvents, DeliveryProofs, Incidents, NotificationLogs trong cùng database để demo luồng nghiệp vụ.
- Bổ sung API điều phối, cập nhật hành trình, POD metadata, incident và notification log.
- Cấu hình YARP API Gateway và giao diện web demo.

## Quan trọng về kiến trúc
Thiết kế gốc yêu cầu 8 microservices với database riêng và RabbitMQ. Bản demo này gom một số nghiệp vụ vào ShipmentService và cùng database để chạy nhanh trên máy cá nhân, chưa phải triển khai microservices độc lập; chưa tích hợp RabbitMQ, JWT thực, SMS/email thật, MinIO upload ảnh/chữ ký.

## Chạy
Mở 3 cửa sổ PowerShell tại thư mục DeliveryHub:

1. Pricing:
`dotnet run --project src/PricingService/PricingService.csproj --urls http://localhost:5001`
2. Shipment + workflow:
`dotnet run --project src/ShipmentService/ShipmentService.csproj --urls http://localhost:5002`
3. Gateway:
`dotnet run --project src/ApiGateway/ApiGateway.csproj --urls http://localhost:5000`

Mở giao diện bằng `python -m http.server 5500 --directory frontend`, sau đó truy cập `http://localhost:5500`. Gateway bật CORS mở cho demo local; không dùng cấu hình này khi triển khai thật.

Trước khi chạy, thay `CHANGE_ME` trong `src/ShipmentService/appsettings.json` bằng mật khẩu PostgreSQL cục bộ. Không commit mật khẩu thật. Có thể dùng biến môi trường `ConnectionStrings__DeliveryHub`.

Gateway route:
- `/api/shipments/*` → ShipmentService
- `/api/workflow/*` → ShipmentService workflow
- `/api/pricing/*` → PricingService

Swagger:
- http://localhost:5001/swagger
- http://localhost:5002/swagger

## Luồng demo
1. Tạo vận đơn (POST /api/shipments).
2. Xác nhận (POST /api/workflow/shipments/{code}/confirm).
3. Tạo tài xế (POST /api/workflow/drivers).
4. Phân công (POST /api/workflow/shipments/{code}/assign).
5. Tài xế nhận/từ chối (POST /api/workflow/assignments/{id}/respond).
6. Cập nhật hành trình (POST /api/workflow/shipments/{code}/events).
7. Xác nhận giao và ghi POD metadata (POST /api/workflow/shipments/{code}/proof).
8. Xem hành trình, sự cố và notification log.

## Lưu ý
POD ở prototype chỉ lưu metadata, chưa upload file ảnh/chữ ký thật vào MinIO. Không xem tính năng nào là đã kiểm thử nếu không có kết quả hoặc ảnh minh chứng tương ứng.
