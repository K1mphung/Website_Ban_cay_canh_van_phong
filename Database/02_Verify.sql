USE GreenOffice24880050;
GO
SELECT Id,Username,Iterations FROM dbo.AdminAccount;
SELECT c.Name,COUNT(p.Id) AS ProductCount FROM dbo.Categories c LEFT JOIN dbo.Products p ON p.CategoryId=c.Id GROUP BY c.Id,c.Name;
SELECT * FROM dbo.Products;
SELECT * FROM dbo.Customers;
SELECT o.Id,o.Status,SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice) AS Total
 FROM dbo.Orders o JOIN dbo.OrderItems i ON i.OrderId=o.Id GROUP BY o.Id,o.Status;
-- Các truy vấn sau phải trả về 0 dòng.
SELECT * FROM dbo.Products WHERE Stock<0 OR Price<=0;
SELECT o.Id FROM dbo.Orders o LEFT JOIN dbo.OrderItems i ON i.OrderId=o.Id GROUP BY o.Id HAVING COUNT(i.ProductId)=0;
SELECT * FROM dbo.AdminAccount WHERE Id<>1;
GO
