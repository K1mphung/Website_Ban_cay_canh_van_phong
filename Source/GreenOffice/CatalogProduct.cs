using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
namespace GreenOffice;

public sealed class CatalogProduct
{
 public int Id{get;init;}
 public string SKU{get;init;}="";
 public string Name{get;init;}="";
 public string Category{get;init;}="";
 public int CategoryId{get;init;}
 public decimal Price{get;init;}
 public int Stock{get;init;}
 public string PriceLabel=>Price.ToString("#,##0.##",CultureInfo.GetCultureInfo("vi-VN"))+" đ";
 public static List<CatalogProduct> Load()=>Db.Query("SELECT p.*,c.Name CategoryName FROM Products p JOIN Categories c ON c.Id=p.CategoryId ORDER BY p.Id").Rows.Cast<DataRow>().Select(r=>new CatalogProduct{
  Id=Convert.ToInt32(r["Id"]),SKU=r["SKU"].ToString()!,Name=r["Name"].ToString()!,Category=r["CategoryName"].ToString()!,CategoryId=Convert.ToInt32(r["CategoryId"]),Price=Convert.ToDecimal(r["Price"]),Stock=Convert.ToInt32(r["Stock"])
 }).ToList();
}

public sealed class ShoppingItem:INotifyPropertyChanged
{
 public int ProductId{get;init;}
 public string SKU{get;set;}="";
 public string Name{get;set;}="";
 public decimal UnitPrice{get;set;}
 public int Stock{get;set;}
 public int Quantity{get;set;}
 public decimal Amount=>UnitPrice*Quantity;
 public string PriceLabel=>UnitPrice.ToString("#,##0.##",CultureInfo.GetCultureInfo("vi-VN"))+" đ";
 public string AmountLabel=>Amount.ToString("#,##0.##",CultureInfo.GetCultureInfo("vi-VN"))+" đ";
 public bool IsValid=>Quantity>0&&Quantity<=Stock;
 public event PropertyChangedEventHandler? PropertyChanged;
 public void Notify()=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(null));
}

public sealed class ShoppingCart
{
 public List<ShoppingItem> Items{get;}=new();
 public int Count=>Items.Sum(x=>x.Quantity);
 public decimal Total=>Items.Sum(x=>x.Amount);
 public event Action? Changed;
 public void Add(CatalogProduct product,int quantity=1)
 {
  if(quantity<=0)throw new Exception("Số lượng cần lớn hơn 0.");
  var item=Items.FirstOrDefault(x=>x.ProductId==product.Id);
  if(item is not null&&item.UnitPrice!=product.Price)throw new Exception("Giá sản phẩm trong giỏ đã khác. Mở giỏ và bấm Cập nhật giá và tồn trước khi thêm tiếp.");
  int combined=checked((item?.Quantity??0)+quantity);
  if(combined>product.Stock)throw new Exception($"{product.Name} chỉ còn {product.Stock} sản phẩm.");
  if(item is null)Items.Add(new ShoppingItem{ProductId=product.Id,SKU=product.SKU,Name=product.Name,UnitPrice=product.Price,Stock=product.Stock,Quantity=quantity});
  else{item.Stock=product.Stock;item.Quantity=combined;item.Notify();}
  Changed?.Invoke();
 }
 public void Change(ShoppingItem item,int delta)
 {
  int next=checked(item.Quantity+delta);
  if(next<=0){Remove(item);return;}
  if(next>item.Stock)throw new Exception($"Sản phẩm chỉ còn {item.Stock} sản phẩm theo lần tải gần nhất.");
  item.Quantity=next;item.Notify();Changed?.Invoke();
 }
 public void SetQuantity(ShoppingItem item,int next)
 {
  if(next<1||next>item.Stock)throw new Exception($"Số lượng cần từ 1 đến {item.Stock}.");
  item.Quantity=next;item.Notify();Changed?.Invoke();
 }
 public void Remove(ShoppingItem item){Items.Remove(item);Changed?.Invoke();}
 public void Clear(){Items.Clear();Changed?.Invoke();}
 public void RefreshPricesAndStock()
 {
  var products=CatalogProduct.Load().ToDictionary(x=>x.Id);
  foreach(var line in Items)
  {
   if(products.TryGetValue(line.ProductId,out var p)){line.Name=p.Name;line.SKU=p.SKU;line.UnitPrice=p.Price;line.Stock=p.Stock;}
   else line.Stock=0;
   line.Notify();
  }
  Changed?.Invoke();
 }
 public CartLine[] ToOrderLines()
 {
  if(Items.Count==0)throw new Exception("Giỏ hàng đang trống.");
  if(Items.Any(x=>!x.IsValid))throw new Exception("Có sản phẩm không đủ tồn kho. Giảm số lượng hoặc xóa sản phẩm đó trước khi lưu.");
  return Items.Select(x=>new CartLine{ProductId=x.ProductId,ProductName=x.Name,UnitPrice=x.UnitPrice,Quantity=x.Quantity}).ToArray();
 }
}
