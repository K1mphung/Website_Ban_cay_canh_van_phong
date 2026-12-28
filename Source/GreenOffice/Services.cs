using System.Data;
using System.Globalization;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
namespace GreenOffice;

public static class Auth
{
 public static bool Login(string user, string password)
 {
  var dt=Db.Query("SELECT PasswordHash, Salt, Iterations FROM AdminAccount WHERE Id=1 AND Username=@u",Db.P("@u",user.Trim()));
  if(dt.Rows.Count!=1)return false;
  var r=dt.Rows[0]; var actual=Rfc2898DeriveBytes.Pbkdf2(password,(byte[])r["Salt"],(int)r["Iterations"],HashAlgorithmName.SHA256,32);
  return CryptographicOperations.FixedTimeEquals(actual,(byte[])r["PasswordHash"]);
 }
 public static void ChangePassword(string oldPassword,string newPassword)
 {
  if(!Login("admin",oldPassword))throw new Exception("Mật khẩu hiện tại không đúng.");
  if(newPassword.Length<10)throw new Exception("Mật khẩu mới cần ít nhất 10 ký tự.");
  byte[] salt=RandomNumberGenerator.GetBytes(16);
  byte[] hash=Rfc2898DeriveBytes.Pbkdf2(newPassword,salt,210000,HashAlgorithmName.SHA256,32);
  Db.Execute("UPDATE AdminAccount SET Salt=@s,PasswordHash=@h,Iterations=210000 WHERE Id=1",Db.P("@s",salt),Db.P("@h",hash));
 }
}
public static class Rules
{
 public static string Required(string value,string label,int max)
 {
  value=value.Trim(); if(value.Length==0||value.Length>max)throw new Exception($"{label} phải có từ 1 đến {max} ký tự."); return value;
 }
 public static int Integer(string value,string label,int min=0)
 {
  if(!int.TryParse(value,NumberStyles.None,CultureInfo.InvariantCulture,out int v)||v<min)throw new Exception($"{label} phải là số nguyên từ {min} trở lên."); return v;
 }
 public static decimal Price(string value)
 {
  if(!decimal.TryParse(value,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal v)||v<=0||v>9999999999999999m||decimal.Round(v,2)!=v)
   throw new Exception("Giá phải lớn hơn 0, tối đa 16 chữ số nguyên và 2 chữ số lẻ. Không nhập dấu phân cách hàng nghìn; dùng dấu chấm cho phần lẻ.");
  return v;
 }
 public static string Phone(string value)
 {
  value=value.Trim();if(!Regex.IsMatch(value,@"^\+?[0-9]{7,15}$"))throw new Exception("Số điện thoại gồm 7 đến 15 chữ số, có thể bắt đầu bằng +.");return value;
 }
 public static string Email(string value)
 {
  value=value.Trim(); if(value.Length>120)throw new Exception("Email tối đa 120 ký tự.");
  if(value.Length>0&&(!MailAddress.TryCreate(value,out var address)||address.Address!=value))throw new Exception("Email không hợp lệ.");return value;
 }
}
public sealed class CartLine
{
 public int ProductId { get; set; }
 public string ProductName { get; set; }="";
 public int Quantity { get; set; }
 public decimal UnitPrice { get; set; }
 public decimal Amount => Quantity*UnitPrice;
}
public static class Store
{
 public static readonly string[] Statuses={"Chờ xác nhận","Đã xác nhận","Đang giao","Hoàn thành","Đã hủy"};
 public static bool CanMove(string current,string next) =>
  (current,next) is ("Chờ xác nhận","Đã xác nhận") or ("Chờ xác nhận","Đã hủy")
   or ("Đã xác nhận","Đang giao") or ("Đã xác nhận","Đã hủy") or ("Đang giao","Hoàn thành");
 public static int CreateOrder(int customerId,IEnumerable<CartLine> cart)
 {
  var lines=cart.ToList();
  if(lines.Count==0)throw new Exception("Đơn hàng phải có ít nhất một sản phẩm.");
  if(lines.Any(x=>x.Quantity<=0)||lines.Select(x=>x.ProductId).Distinct().Count()!=lines.Count)throw new Exception("Chi tiết đơn hàng không hợp lệ.");
  using var c=Db.Open();using var tx=c.BeginTransaction(IsolationLevel.Serializable);
  try
  {
   using var create=Db.Command(c,"INSERT INTO Orders(CustomerId,Status) OUTPUT INSERTED.Id VALUES(@c,N'Chờ xác nhận')",tx,Db.P("@c",customerId));
   int orderId=Convert.ToInt32(create.ExecuteScalar());
   // Sort locks by product id to reduce deadlocks. Price is read from DB, never trusted from UI.
   foreach(var line in lines.OrderBy(x=>x.ProductId))
   {
    using var get=Db.Command(c,"SELECT Price,Stock FROM Products WITH(UPDLOCK,HOLDLOCK) WHERE Id=@id",tx,Db.P("@id",line.ProductId));
    decimal price;int stock;
    using(var r=get.ExecuteReader())
    {
     if(!r.Read())throw new Exception("Sản phẩm không còn tồn tại."); price=r.GetDecimal(0);stock=r.GetInt32(1);
    }
    if(stock<line.Quantity)throw new Exception($"Sản phẩm {line.ProductName} chỉ còn {stock} sản phẩm. Hãy cập nhật giỏ hàng.");
    if(price!=line.UnitPrice)throw new Exception($"Giá sản phẩm {line.ProductName} đã thay đổi. Xóa sản phẩm khỏi giỏ và thêm lại trước khi lưu.");
    using var update=Db.Command(c,"UPDATE Products SET Stock=Stock-@q WHERE Id=@p",tx,Db.P("@q",line.Quantity),Db.P("@p",line.ProductId));update.ExecuteNonQuery();
    using var detail=Db.Command(c,"INSERT INTO OrderItems(OrderId,ProductId,Quantity,UnitPrice) VALUES(@o,@p,@q,@v)",tx,Db.P("@o",orderId),Db.P("@p",line.ProductId),Db.P("@q",line.Quantity),Db.Money("@v",price));detail.ExecuteNonQuery();
   }
   tx.Commit();return orderId;
  }
  catch { tx.Rollback();throw; }
 }
 public static void SetStatus(int orderId,string next)
 {
  using var c=Db.Open();using var tx=c.BeginTransaction(IsolationLevel.Serializable);
  try
  {
   using var read=Db.Command(c,"SELECT Status FROM Orders WITH(UPDLOCK,HOLDLOCK) WHERE Id=@id",tx,Db.P("@id",orderId));
   var current=read.ExecuteScalar() as string ?? throw new Exception("Đơn hàng không còn tồn tại.");
   if(!CanMove(current,next))throw new Exception("Không được chuyển trạng thái này. Đơn hoàn thành hoặc đã hủy không thể đổi trạng thái.");
   if(next=="Đã hủy")
   {
    using var restore=Db.Command(c,"UPDATE p SET Stock=p.Stock+i.Quantity FROM Products p JOIN OrderItems i ON p.Id=i.ProductId WHERE i.OrderId=@id",tx,Db.P("@id",orderId));restore.ExecuteNonQuery();
   }
   using var update=Db.Command(c,"UPDATE Orders SET Status=@s,UpdatedAt=SYSDATETIME() WHERE Id=@id",tx,Db.P("@s",next),Db.P("@id",orderId));update.ExecuteNonQuery();tx.Commit();
  }
  catch { tx.Rollback();throw; }
 }
 public static void DeleteCanceled(int orderId)
 {
  if(Db.Execute("DELETE FROM Orders WHERE Id=@id AND Status=N'Đã hủy'",Db.P("@id",orderId))!=1)
   throw new Exception("Chỉ được xóa đơn đã hủy. Hãy tải lại dữ liệu.");
 }
}
