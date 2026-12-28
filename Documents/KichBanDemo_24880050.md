# Kịch bản demo – MSSV 24880050

Đây là hướng dẫn thao tác và các kết quả mong đợi, chưa phải kết quả chạy đã xác nhận.

1. Mở SSMS, cho thấy database `GreenOffice24880050`, sáu bảng và truy vấn Products. Mở ứng dụng WPF, đăng nhập admin; giới thiệu lưới Cửa hàng và ảnh thật. Chụp màn hình đăng nhập trước khi nhập mật khẩu.
2. Mở Danh mục, tạo `Demo cây để bàn`, đổi tên rồi tìm kiếm. Tạo một danh mục trống riêng để minh họa xóa; không xóa dữ liệu dùng cho demo tiếp theo.
3. Tạo sản phẩm SKU `DEMO50`, tên `Cây kim tiền demo`, danh mục vừa tạo, giá `100000`, tồn `10`. Tìm SKU này và sửa tên. Chụp danh sách cho thấy giá và tồn.
4. Tạo khách hàng `Khách demo 24880050`, số `0982488050`, email `demo50@example.com`, địa chỉ `TP Hồ Chí Minh`. Chụp danh sách sau khi tìm khách vừa tạo.
5. Tại Cửa hàng, tìm DEMO50 và thêm 2 chậu kim tiền vào giỏ; mở Giỏ hàng, chọn khách demo rồi lưu đơn. Tổng kỳ vọng 200.000 VND. Lưu đơn, chụp danh sách và chi tiết. Sản phẩm kỳ vọng còn 8. Kiểm tra lại trên SQL Server.
6. Chuyển đơn từ Chờ xác nhận → Đã xác nhận → Đang giao → Hoàn thành. Mở Thống kê; doanh thu kỳ vọng tăng 200.000 VND so với trước. Tồn vẫn là 8.
7. Tại Cửa hàng, tạo giỏ thứ hai mua 1 chậu kim tiền: tồn kỳ vọng còn 7. Hủy đơn: tồn kỳ vọng trở về 8. Thử cập nhật trạng thái lần nữa để thấy bị chặn. Chụp đơn hủy và tồn sau hủy.
8. Xóa đơn đã hủy. Tồn vẫn là 8. Thử xóa sản phẩm đã có trong đơn hoàn thành; chương trình phải chặn bằng khóa ngoại.
9. Đóng và mở lại ứng dụng, tìm dữ liệu demo. Chụp màn hình Thống kê và SQL Server, ghi nhận kết quả vào checklist.
10. Chạy Verify-Windows.ps1, lưu kết quả build và các truy vấn SQL. Chỉ đánh dấu đạt sau khi có kết quả thực tế.

## Minh chứng chèn vào cuối báo cáo Word

- Ảnh 1: màn hình đăng nhập, không hiển thị mật khẩu.
- Ảnh 2: quản lý danh mục và kết quả tìm kiếm.
- Ảnh 3: sản phẩm DEMO50 trước khi đặt hàng, tồn 10.
- Ảnh 4: thông tin khách hàng demo.
- Ảnh 5: giỏ hàng 2 sản phẩm và tổng 200.000 VND.
- Ảnh 6: đơn Hoàn thành và sản phẩm còn 8.
- Ảnh 7: đơn Đã hủy, so sánh tồn trước và sau hủy.
- Ảnh 8: thống kê doanh thu và dữ liệu trong SQL Server.

Giá trị trên là kỳ vọng của một lần demo mới, chưa có dữ liệu DEMO50 trước đó. Nếu chạy lại, dùng SKU và điện thoại mới hoặc tiếp tục từ dữ liệu hiện có và ghi rõ số liệu ban đầu. Không chỉnh ảnh hoặc dữ liệu để mô phỏng kết quả đã chạy.
