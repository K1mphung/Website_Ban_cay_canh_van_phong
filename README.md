# GreenOffice – Quản lý cửa hàng cây cảnh văn phòng

**Báo cáo tiến độ · MSSV: 24880050**

GreenOffice là ứng dụng quản lý cửa hàng cây cảnh văn phòng, được xây dựng bằng **C# WPF trên .NET 8**, sử dụng **SQL Server** để lưu trữ và quản lý dữ liệu. Ứng dụng chạy trên Windows, phục vụ mô hình **một người quản trị (admin)**.

Giao diện sử dụng màu xanh rừng, nền sáng và ảnh chụp thật, với cách trình bày theo phong cách cửa hàng bán hàng: bộ sưu tập, thẻ sản phẩm, màn hình chi tiết và giỏ hàng. Dự án thể hiện ba thành phần chính: **giao diện, xử lý nghiệp vụ và kết nối database server**.

## 1. Chức năng chính

| Nhóm chức năng | Nội dung |
| --- | --- |
| Tài khoản quản trị | Đăng nhập và đổi mật khẩu admin; mật khẩu được lưu dưới dạng hash kèm salt. |
| Sản phẩm | Thêm, sửa, xóa, tìm kiếm; quản lý mã SKU, danh mục, giá bán, tồn kho và ảnh sản phẩm. |
| Danh mục | Thêm, sửa, xóa và tìm kiếm danh mục sản phẩm. |
| Khách hàng | Thêm, sửa, xóa, tìm kiếm; quản lý họ tên, số điện thoại, email và địa chỉ. |
| Cửa hàng | Xem sản phẩm bằng ảnh thật; tìm theo tên hoặc SKU; lọc danh mục, sắp xếp và lưu sản phẩm yêu thích. |
| Giỏ hàng và đơn hàng | Thêm sản phẩm vào giỏ, điều chỉnh số lượng, chọn khách hàng, tính tổng tiền và lưu đơn hàng. |
| Trạng thái đơn hàng | Theo dõi đơn từ lúc chờ xác nhận đến khi hoàn thành; hỗ trợ hủy đơn ở trạng thái được phép. |
| Thống kê | Tổng hợp sản phẩm, khách hàng, đơn hàng, doanh thu và tồn kho thấp; hiển thị biểu đồ bánh, cột và đường. |
| Báo cáo | Xuất báo cáo Word kèm ảnh giao diện và dữ liệu tại thời điểm chạy ứng dụng. |

Nghiệp vụ tạo đơn kiểm tra giá bán và số lượng tồn kho trước khi lưu. Đơn hàng, chi tiết đơn hàng và thay đổi tồn kho được xử lý trong một transaction. Hủy đơn hợp lệ sẽ hoàn lại tồn kho; ứng dụng chỉ cho phép xóa đơn đã hủy.

## 2. Cấu trúc repository

| Đường dẫn | Nội dung |
| --- | --- |
| `Database/01_CreateDatabase.sql` | Tạo database, các bảng và dữ liệu mẫu ban đầu. |
| `Database/02_Verify.sql` | Kiểm tra dữ liệu và đối chiếu các điều kiện toàn vẹn. |
| `Database/03_ConstraintTests.sql` | Kiểm tra các ràng buộc SQL; dữ liệu thử được rollback sau khi chạy. |
| `Database/04_Statistics.sql` | Các truy vấn đối chiếu số liệu thống kê và ba biểu đồ. |
| `Documents/24880050_BaoCaoTienDo.docx` | Báo cáo tiến độ định dạng Word. |
| `Documents/24880050_BaoCaoTienDo.pdf` | Báo cáo tiến độ định dạng PDF. |
| `Documents/ChecklistKiemThu_24880050.csv` | Danh sách các trường hợp kiểm thử. |
| `Documents/KichBanDemo_24880050.md` | Kịch bản trình bày và demo ứng dụng. |
| `Source/GreenOffice.sln` | Solution của ứng dụng. |
| `Source/GreenOffice/` | Mã nguồn WPF, cấu hình kết nối và tài nguyên ảnh. |
| `.gitignore` | Khai báo các tệp và thư mục không đưa vào Git. |

Trong mã nguồn, `Db.cs` phụ trách kết nối SQL Server; `Services.cs` xử lý xác thực, kiểm tra dữ liệu và nghiệp vụ đơn hàng; `StatisticsView.cs` hiển thị thống kê. Chức năng xuất báo cáo nằm trong `MainWindow.Reporting.cs` và `ReportDocx.cs`.

## 3. Yêu cầu môi trường

- Windows có cài **.NET 8 SDK**.
- Visual Studio Code và công cụ hỗ trợ C# để làm việc với mã nguồn.
- SQL Server đang chạy; tài khoản Windows sử dụng ứng dụng có quyền truy cập database.
- SQL Server Management Studio (SSMS) để chạy script và kiểm tra dữ liệu.
- Internet cho lần restore NuGet đầu tiên nếu máy chưa có các gói cần thiết.

Ảnh mặc định của 5 sản phẩm mẫu và banner đã được lưu trong `Source/GreenOffice/Assets/`. Khi giữ đầy đủ tài nguyên đi kèm, ứng dụng có thể hiển thị các ảnh này mà không cần Internet. Ảnh riêng được chọn từ máy sẽ được ưu tiên hiển thị.

## 4. Cài đặt và chạy bằng VS Code

Mở thư mục gốc `GreenOffice_24880050` trong VS Code. Các lệnh dưới đây chạy từ thư mục chứa `Database`, `Documents` và `Source`.

### Bước 1: Khởi tạo database khi cài lần đầu

1. Mở SSMS, kết nối đến SQL Server bằng **Windows Authentication**.
2. Với dịch vụ **SQL Server (MSSQLSERVER)** trên máy hiện tại, nhập **Server name: `localhost`**.
3. Mở `Database/01_CreateDatabase.sql` và chọn **Execute** để chạy toàn bộ script.
4. Refresh mục **Databases**, kiểm tra đã có database **`GreenOffice24880050`**.

Database sử dụng các bảng: `AdminAccount`, `Categories`, `Products`, `Customers`, `Orders` và `OrderItems`.

Nếu máy đã cài công cụ `sqlcmd`, có thể khởi tạo bằng PowerShell:

```powershell
sqlcmd -S localhost -E -C -b -i .\Database\01_CreateDatabase.sql
```

Nếu database đang có dữ liệu, tiếp tục sử dụng database đó khi cập nhật giao diện hoặc mã nguồn. Không cần khởi tạo lại chỉ để cập nhật UI.

### Bước 2: Kiểm tra cấu hình kết nối

Mở `Source/GreenOffice/database.config`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<database connectionString="Server=localhost;Database=GreenOffice24880050;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=10" />
```

- `Server=localhost`: kết nối SQL Server mặc định trên máy hiện tại, tương ứng dịch vụ `MSSQLSERVER`.
- `Database=GreenOffice24880050`: tên database của ứng dụng.
- `Integrated Security=True`: dùng tài khoản Windows để xác thực với SQL Server.
- `TrustServerCertificate=True`: cho phép kết nối với chứng chỉ của SQL Server trong môi trường demo trên máy.

Nếu dùng SQL Server trên máy khác hoặc instance có tên riêng, thay giá trị `Server` cho đúng môi trường. Mật khẩu đăng nhập admin của ứng dụng khác với cơ chế đăng nhập SQL Server.

### Bước 3: Restore và chạy ứng dụng

Trong VS Code, chọn **Terminal → New Terminal**, sử dụng PowerShell:

```powershell
dotnet restore .\Source\GreenOffice.sln
dotnet build .\Source\GreenOffice.sln -c Release
dotnet run --project .\Source\GreenOffice\GreenOffice.csproj -c Release
```

### Bước 4: Đăng nhập

| Thông tin | Giá trị mặc định |
| --- | --- |
| Tài khoản | `admin` |
| Mật khẩu ban đầu | `Admin@24880050` |

Mật khẩu trên áp dụng cho database được khởi tạo bằng dữ liệu mẫu ban đầu. Nếu đã đổi mật khẩu, sử dụng mật khẩu hiện tại.

## 5. Kiểm tra kết nối database server

Sau khi đăng nhập, bấm **Kiểm tra SQL Server** ở chân cửa sổ. Ứng dụng thực hiện truy vấn mới và hiển thị tên server, tên database cùng thời điểm kiểm tra.

`Db.cs` mở kết nối bằng `Microsoft.Data.SqlClient` và đọc chuỗi kết nối từ `database.config`. Các thao tác quản lý sản phẩm, danh mục, khách hàng và đơn hàng đọc/ghi dữ liệu trên SQL Server.

Có thể đối chiếu trong SSMS:

```sql
USE GreenOffice24880050;
GO

SELECT @@SERVERNAME AS ServerName, DB_NAME() AS DatabaseName;

SELECT
    (SELECT COUNT(*) FROM dbo.Products) AS Products,
    (SELECT COUNT(*) FROM dbo.Categories) AS Categories,
    (SELECT COUNT(*) FROM dbo.Customers) AS Customers,
    (SELECT COUNT(*) FROM dbo.Orders) AS Orders;
```

Chạy `Database/02_Verify.sql` để kiểm tra dữ liệu chi tiết hơn.

## 6. Đơn hàng và ba loại biểu đồ

Luồng xử lý đơn hàng:

**Chờ xác nhận → Đã xác nhận → Đang giao → Hoàn thành**.

Đơn ở trạng thái **Chờ xác nhận** hoặc **Đã xác nhận** có thể chuyển sang **Đã hủy** theo quy tắc nghiệp vụ.

Mục **Thống kê** hiển thị ba loại biểu đồ:

| Biểu đồ | Nội dung | Phạm vi dữ liệu |
| --- | --- | --- |
| Bánh (Pie Chart) | Tỷ trọng doanh thu của từng danh mục. | Toàn bộ đơn đã **Hoàn thành**. |
| Cột (Column Chart) | So sánh số lượng bán của tối đa 6 sản phẩm bán nhiều nhất. | Toàn bộ đơn đã **Hoàn thành**. |
| Đường (Line Chart) | Doanh thu theo tháng trong 6 tháng gần nhất, gồm tháng hiện tại. | Đơn đã **Hoàn thành**, nhóm theo tháng **tạo đơn (`CreatedAt`)**; tháng không có doanh thu hiển thị 0. |

**Doanh thu và số lượng bán chỉ tính các đơn Hoàn thành.** Chỉ tạo sản phẩm hoặc lưu đơn mới ở trạng thái chờ xác nhận sẽ chưa làm phát sinh số liệu doanh thu.

Để demo biểu đồ, tạo khách hàng và đơn hàng có sản phẩm, sau đó chuyển đơn lần lượt đến **Hoàn thành** và mở lại mục **Thống kê**. Script khởi tạo có dữ liệu sản phẩm, danh mục và khách hàng mẫu, nhưng không tạo sẵn đơn hàng.

Nếu chỉ có đơn hoàn thành được tạo trong một tháng, biểu đồ đường chỉ có doanh thu tại tháng đó. Dùng `Database/04_Statistics.sql` để đối chiếu số liệu với giao diện.

## 7. Báo cáo và tài liệu demo

- [Báo cáo tiến độ PDF](Documents/24880050_BaoCaoTienDo.pdf).
- [Báo cáo tiến độ Word](Documents/24880050_BaoCaoTienDo.docx).
- [Checklist kiểm thử](Documents/ChecklistKiemThu_24880050.csv).
- [Kịch bản demo](Documents/KichBanDemo_24880050.md).

Trong ứng dụng, nút **Xuất báo cáo Word** tạo tệp `.docx` kèm 10 ảnh minh chứng lấy từ giao diện đang chạy: kết nối database, sản phẩm, danh mục, khách hàng, giỏ hàng, danh sách đơn hàng, chi tiết đơn hàng và ba biểu đồ. Các ảnh PNG được lưu trong thư mục minh chứng cạnh tệp báo cáo vừa xuất.

Nội dung ảnh phụ thuộc dữ liệu hiện có trong SQL Server và giỏ hàng hiện tại. Chức năng xuất không tự tạo đơn hàng hoặc tự bổ sung doanh thu cho biểu đồ. Nên chuẩn bị dữ liệu demo trước khi xuất báo cáo.

## 8. Biên dịch tập tin thực thi

Chạy từ thư mục gốc của dự án:

```powershell
dotnet publish .\Source\GreenOffice\GreenOffice.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

Tập tin thực thi được tạo tại:

```text
publish/GreenOffice_24880050.exe
```

Khi chuyển sang máy khác, sao chép **toàn bộ thư mục `publish`**, bao gồm `Assets`, `database.config` và các thư viện đi kèm. Bản publish chứa runtime .NET, nhưng vẫn cần SQL Server và database được cấu hình đúng. Nếu thay đổi nơi đặt SQL Server, cập nhật `publish/database.config` trước khi chạy.

## 9. Kiểm tra trước khi demo

- Đăng nhập thành công và dùng nút **Kiểm tra SQL Server** để xác nhận database.
- Thử thêm, sửa, tìm kiếm dữ liệu sản phẩm, danh mục và khách hàng.
- Tạo đơn, kiểm tra tổng tiền và tồn kho; kiểm tra hủy đơn cùng việc hoàn lại tồn kho.
- Hoàn thành ít nhất một đơn để kiểm tra số liệu và ba biểu đồ.
- Đối chiếu giao diện với `02_Verify.sql`, `04_Statistics.sql` và checklist trong `Documents`.
- Có thể chạy `03_ConstraintTests.sql` để kiểm tra các ràng buộc database; script rollback dữ liệu thử sau khi thực hiện.

