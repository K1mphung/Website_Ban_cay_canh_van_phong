-- Chỉ đọc dữ liệu để đối chiếu các biểu đồ, không sửa database.
USE GreenOffice24880050;
GO

-- Tổng quan
SELECT (SELECT COUNT(*) FROM Products) Products,(SELECT COUNT(*) FROM Customers) Customers,(SELECT COUNT(*) FROM Orders) Orders,(SELECT COUNT(*) FROM Orders WHERE Status NOT IN(N'Hoàn thành',N'Đã hủy')) ActiveOrders,COALESCE((SELECT SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice) FROM OrderItems i JOIN Orders o ON o.Id=i.OrderId WHERE o.Status=N'Hoàn thành'),0) Revenue;
GO

-- Biểu đồ bánh: tỷ trọng doanh thu theo danh mục
SELECT c.Name Label,SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice) Value FROM OrderItems i JOIN Orders o ON o.Id=i.OrderId JOIN Products p ON p.Id=i.ProductId JOIN Categories c ON c.Id=p.CategoryId WHERE o.Status=N'Hoàn thành' GROUP BY c.Id,c.Name ORDER BY Value DESC;
GO

-- Biểu đồ cột: số lượng bán theo sản phẩm
SELECT TOP(6) p.Name Label,SUM(CAST(i.Quantity AS bigint)) Value FROM OrderItems i JOIN Orders o ON o.Id=i.OrderId JOIN Products p ON p.Id=i.ProductId WHERE o.Status=N'Hoàn thành' GROUP BY p.Id,p.Name ORDER BY Value DESC,p.Name;
GO

-- Biểu đồ đường: doanh thu 6 tháng theo tháng tạo đơn
WITH Months AS (SELECT DATEADD(month,v.n-5,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1)) MonthStart FROM (VALUES(0),(1),(2),(3),(4),(5)) v(n)) SELECT CONVERT(char(7),m.MonthStart,120) Label,COALESCE(SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice),0) Value FROM Months m LEFT JOIN Orders o ON o.CreatedAt>=m.MonthStart AND o.CreatedAt<DATEADD(month,1,m.MonthStart) AND o.Status=N'Hoàn thành' LEFT JOIN OrderItems i ON i.OrderId=o.Id GROUP BY m.MonthStart ORDER BY m.MonthStart;
GO
