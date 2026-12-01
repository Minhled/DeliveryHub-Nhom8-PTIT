# Tệp bàn giao dạng nhị phân cần bổ sung

Các tệp mã nguồn dạng văn bản và sơ đồ PlantUML đã được commit trực tiếp vào repository. Các tệp nhị phân sau vẫn nằm trong gói bàn giao ZIP ở phía người thực hiện và cần được thêm qua GitHub Web (Add file → Upload files):

- `docs/Bao_cao_DeliveryHub_Nhom8.docx`
- `docs/Bao_cao_DeliveryHub_Nhom8.pdf`
- `assets/4 · Tạo vận đơn, desktop 1280px.png`
- `assets/4 · Tạo vận đơn, các trạng thái ở 390px.png`
- `assets/4 · Tạo vận đơn (bấm thử được).png`
- `source-design/PlantUML_Source_Design.zip` (không bắt buộc vì 11 tệp .puml đã được đưa trực tiếp lên repository)

## Cách bổ sung
1. Giải nén `DeliveryHub_GitHub_Repository.zip` trên máy tính.
2. Mở repository GitHub và chọn **Add file → Upload files**.
3. Tải lên các tệp nhị phân được liệt kê ở trên vào đúng thư mục tương ứng.
4. Commit thay đổi với thông điệp `docs: add report and UI assets`.

Không cần tải lại các tệp `.cs`, `.csproj`, `.json`, `.html`, `.ps1`, `.sln`, `.md`, `.txt` và `.puml` vì các tệp này đã có trong repository.

## Vì sao cần thao tác này
Kênh GitHub hiện dùng trong phiên này hỗ trợ commit nội dung văn bản và Git blobs, nhưng không cung cấp luồng upload tệp nhị phân từ file cục bộ. Vì vậy báo cáo DOCX/PDF và ảnh PNG chưa được truyền vào GitHub bằng công cụ này.