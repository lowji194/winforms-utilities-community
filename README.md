# Bộ tiện ích C# WinForms Community

Thư viện .NET 8 cho các dự án WinForms trên Windows, tách từ hai công cụ `Sap_Xep_App` và `Text_Form_Image`.

- `WindowGrid.Create` tính các ô lưới trên vùng màn hình được cung cấp.
- `ImageText.Draw` chèn văn bản lên bitmap tại tọa độ được chọn.

Build với .NET 8 SDK: `dotnet build Utilities/Utilities.csproj`. Thêm tham chiếu dự án `Utilities` để gọi API từ ứng dụng WinForms. Thư mục `examples/` chứa mã nguồn hai ứng dụng ví dụ được build riêng.

## Ảnh giao diện ví dụ

Ảnh dưới đây được render từ các form WinForms với dữ liệu mẫu.

![Chèn chữ vào ảnh mẫu](docs/screenshots/image-text.png)

![Xem trước với nội dung và vị trí khác](docs/screenshots/image-preview.png)

![Xem trước với cỡ và màu chữ khác](docs/screenshots/image-style.png)

## Giấy phép

[MIT](LICENSE).
