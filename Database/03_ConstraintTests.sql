-- Chạy sau 01_CreateDatabase.sql trên SQL Server. Không để lại dữ liệu thử.
USE GreenOffice24880050;
GO
SET NOCOUNT ON;
SET XACT_ABORT OFF;
BEGIN TRANSACTION;
BEGIN TRY
 DECLARE @c int,@p int,@u int,@o int,@blocked bit;
 INSERT Categories(Name) VALUES(N'__Test24880050_'+CONVERT(nvarchar(36),NEWID())); SET @c=SCOPE_IDENTITY();
 INSERT Products(SKU,Name,CategoryId,Price,Stock) VALUES(CONVERT(nvarchar(30),NEWID()),N'Test product',@c,100,3); SET @p=SCOPE_IDENTITY();
 INSERT Customers(Name,Phone) VALUES(N'Test customer',RIGHT(CONVERT(nvarchar(36),NEWID()),20)); SET @u=SCOPE_IDENTITY();
 SET @blocked=0;
 BEGIN TRY UPDATE Products SET Stock=-1 WHERE Id=@p; END TRY
 BEGIN CATCH IF ERROR_NUMBER()=547 SET @blocked=1; ELSE THROW; END CATCH;
 IF @blocked=0 THROW 51001,N'FAIL negative stock accepted',1;
 SET @blocked=0;
 BEGIN TRY UPDATE Products SET Price=0 WHERE Id=@p; END TRY
 BEGIN CATCH IF ERROR_NUMBER()=547 SET @blocked=1; ELSE THROW; END CATCH;
 IF @blocked=0 THROW 51002,N'FAIL zero price accepted',1;
 SET @blocked=0;
 BEGIN TRY DELETE Categories WHERE Id=@c; END TRY
 BEGIN CATCH IF ERROR_NUMBER()=547 SET @blocked=1; ELSE THROW; END CATCH;
 IF @blocked=0 THROW 51003,N'FAIL category FK not enforced',1;
 INSERT Orders(CustomerId,Status) VALUES(@u,N'Chờ xác nhận'); SET @o=SCOPE_IDENTITY();
 INSERT OrderItems(OrderId,ProductId,Quantity,UnitPrice) VALUES(@o,@p,2,100);
 SET @blocked=0;
 BEGIN TRY DELETE Customers WHERE Id=@u; END TRY
 BEGIN CATCH IF ERROR_NUMBER()=547 SET @blocked=1; ELSE THROW; END CATCH;
 IF @blocked=0 THROW 51004,N'FAIL customer FK not enforced',1;
 SET @blocked=0;
 BEGIN TRY INSERT OrderItems VALUES(@o,@p,1,100); END TRY
 BEGIN CATCH IF ERROR_NUMBER() IN(2601,2627) SET @blocked=1; ELSE THROW; END CATCH;
 IF @blocked=0 THROW 51005,N'FAIL duplicate item accepted',1;
 SET @blocked=0;
 BEGIN TRY UPDATE Orders SET Status=N'INVALID' WHERE Id=@o; END TRY
 BEGIN CATCH IF ERROR_NUMBER()=547 SET @blocked=1; ELSE THROW; END CATCH;
 IF @blocked=0 THROW 51006,N'FAIL invalid status accepted',1;
 DELETE Orders WHERE Id=@o;
 IF EXISTS(SELECT 1 FROM OrderItems WHERE OrderId=@o) THROW 51007,N'FAIL detail cascade',1;
 ROLLBACK;
 PRINT N'PASS 7 checks: stock, price, category FK, customer FK, item uniqueness, status, cascade. Test data rolled back.';
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK;
 THROW;
END CATCH;
GO
