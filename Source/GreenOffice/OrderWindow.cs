using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
namespace GreenOffice;
public class OrderWindow:Window
{
 private readonly ObservableCollection<CartLine> cart=new();
 public OrderWindow(Window owner)
 {
  Owner=owner;Title="Tạo đơn hàng";Width=1050;Height=760;MinWidth=900;MinHeight=600;WindowStartupLocation=WindowStartupLocation.CenterOwner;
  var customers=Db.Query("SELECT Id,Name+N' · '+Phone Name FROM Customers ORDER BY Name");
  var products=Db.Query("SELECT Id,SKU+N' · '+Name+N' | Tồn: '+CONVERT(nvarchar(12),Stock) Name,Name ProductName,Price,Stock FROM Products WHERE Stock>0 ORDER BY Name");
  if(customers.Rows.Count==0||products.Rows.Count==0)throw new Exception("Cần có khách hàng và sản phẩm còn hàng để tạo đơn.");
  var panel=new DockPanel{Margin=new Thickness(24)};var top=new StackPanel();top.Children.Add(UI.Text("Tạo đơn hàng mới",24,true));
  top.Children.Add(UI.Text("Khách hàng *"));var customer=UI.Lookup(customers);top.Children.Add(customer);
  top.Children.Add(UI.Text("Sản phẩm *"));var product=UI.Lookup(products);top.Children.Add(product);
  var bar=new StackPanel{Orientation=Orientation.Horizontal};bar.Children.Add(UI.Text("Số lượng"));var qty=new TextBox{Text="1",Width=95,Margin=new Thickness(12,4,12,4)};bar.Children.Add(qty);top.Children.Add(bar);
  DockPanel.SetDock(top,Dock.Top);panel.Children.Add(top);
  var footer=new StackPanel();var total=UI.Text("Tổng cộng: 0 VND",22,true);footer.Children.Add(total);
  footer.Children.Add(UI.Text("Tồn kho được trừ khi lưu đơn. Hủy đơn sẽ hoàn kho. Đơn đã lưu giữ nguyên sản phẩm và đơn giá."));
  var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};footer.Children.Add(buttons);DockPanel.SetDock(footer,Dock.Bottom);panel.Children.Add(footer);
  var grid=UI.Grid(("Sản phẩm","ProductName",null),("Số lượng","Quantity",null),("Đơn giá","UnitPrice","{0:#,##0.##}"),("Thành tiền","Amount","{0:#,##0.##}"));grid.ItemsSource=cart;panel.Children.Add(grid);
  void Update(){grid.Items.Refresh();total.Text=$"Tổng cộng: {cart.Sum(l=>l.Amount):#,##0.##} VND";}
  bar.Children.Add(UI.Button("Thêm vào đơn",()=>{
   var row=product.SelectedItem as DataRowView??throw new Exception("Chọn sản phẩm.");int amount=Rules.Integer(qty.Text,"Số lượng",1),id=Convert.ToInt32(row["Id"]);var old=cart.FirstOrDefault(l=>l.ProductId==id);
   int combined=checked(amount+(old?.Quantity??0));if(combined>Convert.ToInt32(row["Stock"]))throw new Exception("Số lượng trong giỏ vượt tồn kho.");
   if(old!=null)old.Quantity=combined;else cart.Add(new CartLine{ProductId=id,ProductName=row["ProductName"].ToString()!,Quantity=amount,UnitPrice=Convert.ToDecimal(row["Price"])});Update();
  }));
  bar.Children.Add(UI.Button("Bỏ dòng đã chọn",()=>{if(grid.SelectedItem is not CartLine line)throw new Exception("Chọn dòng cần bỏ.");cart.Remove(line);Update();}));
  buttons.Children.Add(UI.Button("Lưu đơn hàng",()=>{
   if(customer.SelectedValue is not int customerId)throw new Exception("Chọn khách hàng.");
   if(!UI.Confirm("Lưu đơn và trừ tồn kho?"))return;
   int id=Store.CreateOrder(customerId,cart);MessageBox.Show($"Đã tạo đơn #{id}.");DialogResult=true;
  }));buttons.Children.Add(UI.Button("Đóng",Close));Content=panel;
 }
}
