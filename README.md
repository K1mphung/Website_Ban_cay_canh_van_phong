# GreenOffice báo cáo tiến độ 24880050

Ứng dụng C# WPF quản lý cửa hàng cây cảnh văn phòng, kết nối SQL Server. Giao diện mới dùng màu xanh rừng, nền sáng, ảnh chụp thật và cách trình bày như cửa hàng bán hàng: bộ sưu tập, thẻ sản phẩm, chi tiết và giỏ hàng.

**Ảnh đã nằm sẵn trong gói:** 5 sản phẩm mẫu và banner. Không cần Internet để hiển thị các ảnh này. Ảnh riêng đã chọn từ máy vẫn được ưu tiên.

## Báo cáo và ba loại biểu đồ

Mục Thống kê bổ sung biểu đồ bánh (tỷ trọng doanh thu theo danh mục), cột (so sánh số lượng bán) và đường (doanh thu 6 tháng theo tháng tạo đơn của các đơn đã Hoàn thành). Nút Xuất báo cáo Word tạo .docx có 10 ảnh từ giao diện WPF đang chạy và SQL Server hiện tại. Xem HUONG_DAN_XUAT_BAO_CAO.md để lấy báo cáo kèm ảnh, rồi lưu thành .doc trong Word nếu cần. Bản nội dung trong Documents chưa có ảnh thực tế.

## Chạy bằng VS Code

Giải nén và mở thư mục GreenOffice_24880050. Trong Terminal PowerShell:

```powershell
dotnet restore .\Source\GreenOffice.sln
dotnet run --project .\Source\GreenOffice\GreenOffice.csproj
```

Cần Windows và .NET 8 SDK. SQL Server (MSSQLSERVER) cần đang chạy; Source/GreenOffice/database.config dùng Server=localhost và database GreenOffice24880050. Dùng mật khẩu admin hiện tại; mật khẩu demo ban đầu là Admin@24880050 nếu chưa từng đổi. Giữ database đang có, không chạy lại script tạo dữ liệu khi cập nhật giao diện.

Có thể chạy `powershell -ExecutionPolicy Bypass -File .\Start-GreenOffice.ps1` để restore và mở ứng dụng trong một lệnh. Restore NuGet lần đầu có thể cần Internet; ảnh mặc định đã có sẵn.

## Các thay đổi chính

- Đăng nhập hai cột với ảnh góc xanh; thanh điều hướng và biểu mẫu đồng bộ màu, chữ, khoảng cách.
- Banner ảnh thật, danh mục có số sản phẩm, ô tìm kiếm có hướng dẫn, sắp xếp và bộ lọc yêu thích.
- Thẻ sản phẩm có ảnh lớn, nhãn tồn kho, giá rõ và nút Thêm vào giỏ; số cột điều chỉnh theo độ rộng cửa sổ.
- Chi tiết có ảnh lớn, số lượng tăng/giảm, mô tả và lưu ý chăm sóc; giỏ có ảnh, tổng tiền, khách hàng và lưu đơn.
- Nút Kiểm tra SQL Server ở chân cửa sổ thực hiện truy vấn mới, hiển thị tên server và database đang kết nối.
- Ảnh JPEG được đính kèm trong Assets/Photos; thông tin nguồn trong PHOTO_SOURCES.md.

## Thành phần gói

Source chứa solution WPF .NET 8; Database giữ ba script SQL; Documents chứa báo cáo Word, checklist và kịch bản demo. HUONG_DAN_CAP_NHAT_UI.md hướng dẫn cập nhật, CHECKLIST_UX.md liệt kê các ca cần kiểm tra trên Windows. Download-Photos.ps1 là công cụ tải lại ảnh tùy chọn, không cần chạy để có ảnh mặc định.

## Kiểm tra

Đã kiểm tra cấu hình XML/JSON, tệp ảnh và đóng gói; đã đối chiếu để giữ nguyên Db.cs, Services.cs và các script SQL. Chưa biên dịch hoặc chạy WPF/SQL Server trong môi trường chuẩn bị. Chạy Verify-Windows.ps1 và checklist trên máy Windows để xác nhận trước khi nộp. Bìa báo cáo giữ MSSV 24880050; họ tên, lớp và giảng viên còn để trống.
