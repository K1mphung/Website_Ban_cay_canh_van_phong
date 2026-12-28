-- Chạy toàn bộ script trong SQL Server Management Studio.
-- Script chạy lại không xóa hay tạo lại dữ liệu hiện có.
USE master;
GO
IF DB_ID(N'GreenOffice24880050') IS NULL
    CREATE DATABASE GreenOffice24880050;
GO
USE GreenOffice24880050;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.AdminAccount',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.AdminAccount(
  Id int NOT NULL CONSTRAINT PK_Admin PRIMARY KEY CONSTRAINT CK_OneAdmin CHECK(Id=1),
  Username nvarchar(30) NOT NULL UNIQUE CONSTRAINT CK_AdminName CHECK(Username=N'admin'),
  PasswordHash varbinary(32) NOT NULL, Salt varbinary(16) NOT NULL,
  Iterations int NOT NULL CHECK(Iterations>=100000)
 );
 CREATE TABLE dbo.Categories(
  Id int IDENTITY PRIMARY KEY,Name nvarchar(100) NOT NULL UNIQUE,
  CONSTRAINT CK_CategoryName CHECK(LEN(LTRIM(RTRIM(Name)))>0)
 );
 CREATE TABLE dbo.Products(
  Id int IDENTITY PRIMARY KEY,SKU nvarchar(30) NOT NULL UNIQUE,
  Name nvarchar(150) NOT NULL,CategoryId int NOT NULL REFERENCES dbo.Categories(Id),
  Price decimal(18,2) NOT NULL CHECK(Price>0),Stock int NOT NULL CHECK(Stock>=0),
  CONSTRAINT CK_ProductName CHECK(LEN(LTRIM(RTRIM(Name)))>0),
  CONSTRAINT CK_ProductSku CHECK(LEN(LTRIM(RTRIM(SKU)))>0)
 );
 CREATE TABLE dbo.Customers(
  Id int IDENTITY PRIMARY KEY,Name nvarchar(100) NOT NULL,
  Phone nvarchar(20) NOT NULL UNIQUE,Email nvarchar(120) NOT NULL DEFAULT N'',
  Address nvarchar(250) NOT NULL DEFAULT N'',
  CONSTRAINT CK_CustomerName CHECK(LEN(LTRIM(RTRIM(Name)))>0)
 );
 CREATE TABLE dbo.Orders(
  Id int IDENTITY PRIMARY KEY,CustomerId int NOT NULL REFERENCES dbo.Customers(Id),
  CreatedAt datetime2 NOT NULL DEFAULT SYSDATETIME(),UpdatedAt datetime2 NOT NULL DEFAULT SYSDATETIME(),
  Status nvarchar(30) NOT NULL CHECK(Status IN(N'Chờ xác nhận',N'Đã xác nhận',N'Đang giao',N'Hoàn thành',N'Đã hủy'))
 );
 CREATE TABLE dbo.OrderItems(
  OrderId int NOT NULL REFERENCES dbo.Orders(Id) ON DELETE CASCADE,
  ProductId int NOT NULL REFERENCES dbo.Products(Id),
  Quantity int NOT NULL CHECK(Quantity>0),UnitPrice decimal(18,2) NOT NULL CHECK(UnitPrice>0),
  PRIMARY KEY(OrderId,ProductId)
 );
 CREATE INDEX IX_Products_CategoryId ON dbo.Products(CategoryId);
 CREATE INDEX IX_Orders_CustomerId ON dbo.Orders(CustomerId);
 CREATE INDEX IX_Orders_StatusDate ON dbo.Orders(Status,CreatedAt);
 CREATE INDEX IX_OrderItems_ProductId ON dbo.OrderItems(ProductId);
END;
COMMIT;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.AdminAccount WHERE Id=1)
 INSERT dbo.AdminAccount(Id,Username,PasswordHash,Salt,Iterations)
 VALUES(1,N'admin',0x16d8a9454f3f2f55c7952d8fd2750345ac9a3cd4ef3a8af323d786c54de2e374,0x77a80c24880050b431a7bb2c3b4c5d6e,210000);
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Categories)
BEGIN
 INSERT dbo.Categories(Name) VALUES(N'Cây để bàn'),(N'Cây đặt sàn'),(N'Chậu và vật tư');
 INSERT dbo.Products(SKU,Name,CategoryId,Price,Stock)
 SELECT N'KKDB',N'Kim ngân để bàn',Id,180000,12 FROM dbo.Categories WHERE Name=N'Cây để bàn'
 UNION ALL SELECT N'TLDB',N'Trầu bà để bàn',Id,120000,10 FROM dbo.Categories WHERE Name=N'Cây để bàn'
 UNION ALL SELECT N'SDDB',N'Sen đá để bàn',Id,65000,20 FROM dbo.Categories WHERE Name=N'Cây để bàn'
 UNION ALL SELECT N'LHDS',N'Lưỡi hổ đặt sàn',Id,250000,8 FROM dbo.Categories WHERE Name=N'Cây đặt sàn'
 UNION ALL SELECT N'CCS12',N'Chậu sứ 12 cm',Id,35000,4 FROM dbo.Categories WHERE Name=N'Chậu và vật tư';
END;
IF NOT EXISTS(SELECT 1 FROM dbo.Customers)
 INSERT dbo.Customers(Name,Phone,Email,Address) VALUES
 (N'Nguyễn Minh An',N'0901234567',N'an@example.com',N'TP Hồ Chí Minh'),
 (N'Trần Thảo Vy',N'0912345678',N'vy@example.com',N'Thủ Đức');
-- Đơn hàng được tạo qua ứng dụng để có chứng cứ thao tác và bảo toàn tồn kho.
GO
