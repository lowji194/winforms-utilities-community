# Bộ tiện ích C# WinForms Community

Thư viện .NET 8 cho các dự án WinForms trên Windows, tách từ hai công cụ `Sap_Xep_App` và `Text_Form_Image`.

- `WindowGrid.Create` tính các ô lưới trên vùng màn hình được cung cấp.
- `ImageText.Draw` chèn văn bản lên bitmap tại tọa độ được chọn.

Build với .NET 8 SDK: `dotnet build Utilities/Utilities.csproj`. Thêm tham chiếu dự án `Utilities` để gọi API từ ứng dụng WinForms. Thư mục `examples/` chứa mã nguồn hai ứng dụng ví dụ được build riêng.

## Ảnh giao diện ví dụ

Ảnh đầu tiên là form WinForms với dữ liệu mẫu. Hình thứ hai minh họa tọa độ và kích thước các ô của WindowGrid.

![Chèn chữ vào ảnh mẫu](docs/screenshots/image-text.png)

![Chia vùng hiển thị thành sáu ô với WindowGrid](docs/screenshots/winforms-window-grid.png)

## Giấy phép

[MIT](LICENSE).
