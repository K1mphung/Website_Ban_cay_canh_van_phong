using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace GreenOffice;

public sealed class StoreCartWindow:Window
{
 private readonly ShoppingCart cart;
 private readonly StackPanel lines=new();
 private readonly TextBlock subtotal=UI.Text("",26,true);
 private readonly TextBlock count=UI.Text("",14);
 private readonly ComboBox customer=new(){MinWidth=200,DisplayMemberPath="Name",SelectedValuePath="Id"};
 private readonly Button submit;
 private readonly TextBlock warning=UI.Text("",13);
 public int? CreatedOrderId{get;private set;}
 public StoreCartWindow(Window owner,ShoppingCart cart)
 {
  this.cart=cart;Owner=owner;Title="Giỏ hàng và lập đơn | GreenOffice";Width=1080;Height=Math.Min(760,SystemParameters.WorkArea.Height-45);MinWidth=930;MinHeight=600;WindowStartupLocation=WindowStartupLocation.CenterOwner;
  var root=new DockPanel{Margin=new Thickness(28)};var heading=new DockPanel();var close=UI.Button("Tiếp tục chọn cây",Close);DockPanel.SetDock(close,Dock.Right);heading.Children.Add(close);var title=UI.Text("Giỏ hàng của bạn",29);title.FontFamily=new FontFamily("Georgia");heading.Children.Add(title);DockPanel.SetDock(heading,Dock.Top);root.Children.Add(heading);
  var steps=UI.Text("01  CHỌN CÂY     /     02  GIỎ HÀNG     /     03  LẬP ĐƠN",11,true);steps.Foreground=Botanical.Brush("#7D8B70");steps.Margin=new Thickness(0,4,0,22);DockPanel.SetDock(steps,Dock.Top);root.Children.Add(steps);
  var layout=new Grid();layout.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});layout.ColumnDefinitions.Add(new(){Width=new GridLength(330)});
  var list=new ScrollViewer{Content=lines,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Margin=new Thickness(0,0,22,0)};layout.Children.Add(list);
  var right=new StackPanel();var summaryTitle=UI.Text("Tóm tắt đơn hàng",23);summaryTitle.FontFamily=new FontFamily("Georgia");right.Children.Add(summaryTitle);count.Foreground=Botanical.Brush("#7D8972");right.Children.Add(count);right.Children.Add(UI.Text("Khách hàng *",13,true));right.Children.Add(customer);var addCustomer=UI.Quiet(UI.Button("+  Thêm khách hàng mới",AddCustomer));addCustomer.Margin=new Thickness(0);addCustomer.Padding=new Thickness(0,6,0,6);addCustomer.HorizontalAlignment=HorizontalAlignment.Left;right.Children.Add(addCustomer);
  var separator=new Border{Height=1,Background=Botanical.Brush("#D8E1D0"),Margin=new Thickness(0,17,0,17)};right.Children.Add(separator);
  right.Children.Add(UI.Text("Tổng tiền sản phẩm",13));right.Children.Add(subtotal);var storeNote=UI.Text("Lập đơn tại cửa hàng",12);storeNote.Foreground=Botanical.Brush("#7D8972");right.Children.Add(storeNote);
  warning.Foreground=Botanical.Brush("#A34732");right.Children.Add(warning);
  submit=UI.Button("Lưu đơn hàng",SaveOrder);UI.WithIcon(submit,"\uE73E","Xác nhận & lưu đơn");submit.Padding=new Thickness(20,14,20,14);submit.Margin=new Thickness(0,18,0,8);right.Children.Add(submit);
  var refresh=UI.Quiet(UI.Button("Cập nhật giá và tồn",()=>{if(UI.Confirm("Đọc lại giá và tồn kho từ database? Tổng tiền giỏ sẽ cập nhật theo giá hiện tại."))cart.RefreshPricesAndStock();}));refresh.FontSize=12;right.Children.Add(refresh);
  var note=UI.Text("Tồn kho được trừ khi lưu thành công. Đơn mới ở trạng thái Chờ xác nhận; hủy đơn hợp lệ sẽ hoàn kho.",12);note.Foreground=Botanical.Brush("#7D8976");right.Children.Add(note);
  var summary=UI.Card(new ScrollViewer{Content=right,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});summary.Margin=new Thickness(0);Grid.SetColumn(summary,1);layout.Children.Add(summary);root.Children.Add(layout);Content=root;
  LoadCustomers();cart.Changed+=Render;Closed+=(_,_)=>cart.Changed-=Render;Render();
 }
 private void LoadCustomers(int? selectedId=null)
 {
  var data=Db.Query("SELECT Id,Name+N' · '+Phone Name FROM Customers ORDER BY Name");customer.ItemsSource=data.DefaultView;
  if(selectedId is not null)customer.SelectedValue=selectedId;else if(data.Rows.Count>0)customer.SelectedIndex=0;
 }
 private void Render()
 {
  lines.Children.Clear();count.Text=$"{cart.Count} sản phẩm · {cart.Items.Count} dòng";subtotal.Text=cart.Total.ToString("#,##0.##",CultureInfo.GetCultureInfo("vi-VN"))+" đ";
  submit.IsEnabled=cart.Items.Count>0&&cart.Items.All(x=>x.IsValid);warning.Text=cart.Items.Any(x=>!x.IsValid)?"Một số sản phẩm không đủ tồn kho. Giảm số lượng hoặc xóa dòng trước khi lưu.":"";
  if(cart.Items.Count==0){var empty=new StackPanel{Margin=new Thickness(25,60,25,25)};empty.Children.Add(UI.Text("Giỏ hàng đang chờ một chút xanh.",24,true));empty.Children.Add(UI.Text("Quay lại cửa hàng để chọn sản phẩm bạn thích.",14));empty.Children.Add(UI.Button("Khám phá sản phẩm",Close));lines.Children.Add(empty);return;}
  foreach(var line in cart.Items)
  {
   var row=new Grid();row.ColumnDefinitions.Add(new(){Width=new GridLength(115)});row.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});row.ColumnDefinitions.Add(new(){Width=new GridLength(108)});
   var image=Botanical.Picture(line.SKU,118);image.Margin=new Thickness(0,0,18,0);row.Children.Add(image);
   var description=new StackPanel();description.Children.Add(UI.Text(line.Name,16,true));var sku=UI.Text("SKU: "+line.SKU,11);sku.Foreground=Botanical.Brush("#8A947E");sku.Margin=new Thickness(0,0,0,3);description.Children.Add(sku);description.Children.Add(UI.Text(line.PriceLabel,14));
   var controls=new StackPanel{Orientation=Orientation.Horizontal};var minus=UI.Button("−",()=>cart.Change(line,-1));minus.MinHeight=30;minus.Width=30;minus.Padding=new Thickness(0);minus.Margin=new Thickness(0,4,6,0);controls.Children.Add(minus);var qty=UI.Text(line.Quantity.ToString(),15,true);qty.MinWidth=25;qty.TextAlignment=TextAlignment.Center;controls.Children.Add(qty);var plus=UI.Button("+",()=>cart.Change(line,1));plus.MinHeight=30;plus.Width=30;plus.Padding=new Thickness(0);plus.Margin=new Thickness(6,4,6,0);controls.Children.Add(plus);description.Children.Add(controls);
   if(!line.IsValid){var stock=UI.Text($"Chỉ còn {line.Stock} sản phẩm",12);stock.Foreground=Botanical.Brush("#A34732");description.Children.Add(stock);}
   Grid.SetColumn(description,1);row.Children.Add(description);
   var amount=new StackPanel{HorizontalAlignment=HorizontalAlignment.Right};amount.Children.Add(UI.Text(line.AmountLabel,14,true));var remove=UI.Button("Bỏ sản phẩm",()=>cart.Remove(line));remove.FontSize=11;remove.Padding=new Thickness(6,5,6,5);remove.Background=Brushes.Transparent;remove.BorderThickness=new Thickness(0);remove.Foreground=Botanical.Brush("#8C755D");amount.Children.Add(remove);Grid.SetColumn(amount,2);row.Children.Add(amount);
   var card=UI.Card(row);card.Margin=new Thickness(0,0,0,14);lines.Children.Add(card);
  }
 }
 private void AddCustomer()
 {
  var editor=new EditorWindow(this,"Thêm khách hàng");editor.AddText("Name","Họ và tên *");editor.AddText("Phone","Số điện thoại *");editor.AddText("Email","Email");editor.AddText("Address","Địa chỉ");int? created=null;
  editor.OnSave=()=>{
   var name=Rules.Required(editor.Value("Name"),"Họ tên",100);var phone=Rules.Phone(editor.Value("Phone"));var email=Rules.Email(editor.Value("Email"));var address=editor.Value("Address");if(address.Length>250)throw new Exception("Địa chỉ tối đa 250 ký tự.");
   using var c=Db.Open();using var cmd=Db.Command(c,"INSERT INTO Customers(Name,Phone,Email,Address) OUTPUT INSERTED.Id VALUES(@n,@p,@e,@a)",null,Db.P("@n",name),Db.P("@p",phone),Db.P("@e",email),Db.P("@a",address));created=Convert.ToInt32(cmd.ExecuteScalar());
  };
  if(editor.ShowDialog()==true)LoadCustomers(created);
 }
 private void SaveOrder()
 {
  if(customer.SelectedValue is not int customerId)throw new Exception("Chọn khách hàng hoặc thêm khách hàng mới.");
  var orderLines=cart.ToOrderLines();if(!UI.Confirm("Lưu đơn hàng và trừ số lượng tồn kho?"))return;
  submit.IsEnabled=false;
  try{int id=Store.CreateOrder(customerId,orderLines);CreatedOrderId=id;cart.Clear();MessageBox.Show(this,$"Đã tạo đơn #{id}.\nTrạng thái: Chờ xác nhận.\nMở mục Đơn hàng để theo dõi và cập nhật.","Lưu đơn thành công",MessageBoxButton.OK,MessageBoxImage.Information);DialogResult=true;}
  finally{if(IsVisible)submit.IsEnabled=cart.Items.Count>0&&cart.Items.All(x=>x.IsValid);}
 }
}
