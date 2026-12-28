using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace GreenOffice;
public partial class MainWindow:Window
{
 private readonly ContentControl body=new();
 private readonly ShoppingCart cart=new();
 private readonly Button cartButton;
 private Action refresh=()=>{};
 private readonly List<Button> navigation=new();
 private void MarkPage(string title){foreach(var button in navigation){bool active=button.Tag?.ToString()==title;button.Background=Botanical.Brush(active?"#234F3C":"#FFFFFF");button.Foreground=active?Brushes.White:Botanical.Brush("#6B7C61");}}
 public MainWindow()
 {
  Title="GreenOffice | Cửa hàng cây cảnh văn phòng | 24880050";Width=Math.Min(1420,SystemParameters.WorkArea.Width-30);Height=Math.Min(920,SystemParameters.WorkArea.Height-35);MinWidth=1040;MinHeight=650;WindowStartupLocation=WindowStartupLocation.CenterScreen;
  var root=new DockPanel();
  var ribbon=UI.Text("GREENOFFICE  ·  CHĂM CHÚT GÓC XANH, ĐÓN NGÀY MỚI AN LÀNH",10,true);ribbon.TextAlignment=TextAlignment.Center;ribbon.Foreground=Botanical.Brush("#E8F0DE");ribbon.Margin=new Thickness(24,8,24,8);var ribbonFrame=new Border{Background=Botanical.Brush("#234F3C"),Child=ribbon};DockPanel.SetDock(ribbonFrame,Dock.Top);root.Children.Add(ribbonFrame);
  var header=new StackPanel{Margin=new Thickness(32,17,32,13)};var top=new DockPanel();
  var brand=new StackPanel{Margin=new Thickness(0,0,22,0)};var logo=UI.Text("GreenOffice",30);logo.FontFamily=new FontFamily("Georgia");logo.Margin=new Thickness(0,0,0,3);brand.Children.Add(logo);var subtitle=UI.Text("CÂY XANH & KHÔNG GIAN LÀM VIỆC",9,true);subtitle.Foreground=Botanical.Brush("#8A967E");subtitle.Margin=new Thickness(0);brand.Children.Add(subtitle);DockPanel.SetDock(brand,Dock.Left);top.Children.Add(brand);
  var account=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
  cartButton=UI.Primary(UI.Button("Giỏ hàng · 0",OpenCart));UI.WithIcon(cartButton,"\uE7BF","Giỏ hàng · 0");cartButton.MinWidth=150;account.Children.Add(cartButton);
  var report=UI.Button("Xuất báo cáo Word",ExportReport);report.ToolTip="Xuất báo cáo kèm ảnh giao diện hiện tại và ba biểu đồ từ SQL Server";account.Children.Add(report);
  var user=UI.Button("Admin ▾",()=>{});var menu=new ContextMenu();var password=new MenuItem{Header="Đổi mật khẩu"};password.Click+=(_,_)=>UI.Safe(ChangePassword);menu.Items.Add(password);var close=new MenuItem{Header="Thoát ứng dụng"};close.Click+=(_,_)=>Close();menu.Items.Add(close);user.Click+=(_,_)=>{user.ContextMenu=menu;menu.PlacementTarget=user;menu.IsOpen=true;};account.Children.Add(user);DockPanel.SetDock(account,Dock.Right);top.Children.Add(account);header.Children.Add(top);
  var tabs=new WrapPanel{Margin=new Thickness(0,17,0,0),HorizontalAlignment=HorizontalAlignment.Left};
  foreach(var item in new (string,Action)[]{("Cửa hàng",ShowStoreFront),("Sản phẩm",Products),("Danh mục",Categories),("Khách hàng",Customers),("Đơn hàng",Orders),("Thống kê",Dashboard)})
  {
   var button=UI.Button(item.Item1,()=>{item.Item2();MarkPage(item.Item1);});button.Tag=item.Item1;button.Padding=new Thickness(18,9,18,9);button.Margin=new Thickness(0,0,7,0);button.Background=Brushes.White;button.BorderThickness=new Thickness(0);navigation.Add(button);tabs.Children.Add(button);
  }
  header.Children.Add(tabs);var headerBorder=new Border{Child=header,Background=Brushes.White,BorderBrush=Botanical.Brush("#E0E7D8"),BorderThickness=new Thickness(0,0,0,1)};DockPanel.SetDock(headerBorder,Dock.Top);root.Children.Add(headerBorder);
  var footer=new DockPanel{Margin=new Thickness(32,2,32,4)};var connection=UI.Quiet(UI.Button("Kiểm tra SQL Server  ↗",()=>{
   var r=Db.Query("SELECT CONVERT(nvarchar(128),@@SERVERNAME) ServerName,DB_NAME() DatabaseName").Rows[0];
   MessageBox.Show(this,$"Đã kết nối database server thành công.\n\nServer: {r["ServerName"]}\nDatabase: {r["DatabaseName"]}\nThời điểm: {DateTime.Now:dd/MM/yyyy HH:mm:ss}","Kết nối dữ liệu",MessageBoxButton.OK,MessageBoxImage.Information);
  }));connection.MinHeight=24;connection.FontSize=11;connection.Padding=new Thickness(8,3,8,3);connection.Margin=new Thickness(0);connection.Foreground=Botanical.Brush("#7B8970");DockPanel.SetDock(connection,Dock.Right);footer.Children.Add(connection);
  var foot=UI.Text("GreenOffice · Không gian quản trị · MSSV 24880050",11);foot.Foreground=Botanical.Brush("#89947D");foot.Margin=new Thickness(0,5,0,3);footer.Children.Add(foot);DockPanel.SetDock(footer,Dock.Bottom);root.Children.Add(footer);body.Margin=new Thickness(24);root.Children.Add(body);Content=root;
  cart.Changed+=()=>UI.WithIcon(cartButton,"\uE7BF",$"Giỏ hàng · {cart.Count}");
  Loaded+=(_,_)=>UI.Safe(()=>{ShowStoreFront();MarkPage("Cửa hàng");});
 }
 private void ShowStoreFront(){body.Margin=new Thickness(0);body.Content=new StoreFrontView(cart,OpenCart,()=>{Products();MarkPage("Sản phẩm");});refresh=()=>{if(body.Content is StoreFrontView view)view.Reload();};}
 private void OpenCart()
 {
  var window=new StoreCartWindow(this,cart);
  if(window.ShowDialog()==true){if(body.Content is StoreFrontView view)view.Reload();else refresh();}
 }
 private (DockPanel Panel,WrapPanel Bar,TextBox Search,DataGrid Grid) Page(string title,params (string,string,string?)[] columns)
 {
  body.Margin=new Thickness(28);var panel=new DockPanel();var heading=UI.Text(title,28,true);DockPanel.SetDock(heading,Dock.Top);panel.Children.Add(heading);var help=UI.Text("Quản lý dữ liệu cửa hàng · Chọn một dòng để sửa hoặc xem chi tiết",13);help.Foreground=Botanical.Brush("#74816F");DockPanel.SetDock(help,Dock.Top);panel.Children.Add(help);
  var bar=new WrapPanel{Margin=new Thickness(0,12,0,0)};var search=new TextBox{Width=260,ToolTip="Nhập từ khóa rồi bấm Tìm kiếm hoặc Enter"};var searchField=UI.SearchField(search,"Tìm trong danh sách…");searchField.Margin=new Thickness(0,4,8,4);bar.Children.Add(searchField);
  bar.Children.Add(UI.Button("Tìm kiếm",()=>refresh()));bar.Children.Add(UI.Button("Tải lại",()=>refresh()));
  search.KeyDown+=(_,e)=>{if(e.Key==System.Windows.Input.Key.Enter)UI.Safe(()=>refresh());};
  DockPanel.SetDock(bar,Dock.Top);panel.Children.Add(bar);var grid=UI.Grid(columns);var list=new DockPanel();var count=UI.Text("",12);count.Foreground=Botanical.Brush("#74816F");DockPanel.SetDock(count,Dock.Bottom);list.Children.Add(count);
  var empty=UI.Text("Chưa có dữ liệu phù hợp. Thêm bản ghi mới hoặc đổi từ khóa tìm kiếm.",14);empty.HorizontalAlignment=HorizontalAlignment.Center;empty.VerticalAlignment=VerticalAlignment.Center;empty.IsHitTestVisible=false;
  var layers=new System.Windows.Controls.Grid();layers.Children.Add(grid);layers.Children.Add(empty);list.Children.Add(layers);
  var descriptor=System.ComponentModel.DependencyPropertyDescriptor.FromProperty(ItemsControl.ItemsSourceProperty,typeof(DataGrid));EventHandler updateCount=(_,_)=>{count.Text=$"{grid.Items.Count} bản ghi";empty.Visibility=grid.Items.Count==0?Visibility.Visible:Visibility.Collapsed;};descriptor.AddValueChanged(grid,updateCount);grid.Unloaded+=(_,_)=>descriptor.RemoveValueChanged(grid,updateCount);
  var container=UI.Card(list);container.Margin=new Thickness(0,12,0,0);panel.Children.Add(container);body.Content=panel;
  return(panel,bar,search,grid);
 }
 private static int RowId(DataRowView row)=>Convert.ToInt32(row["Id"]);
 private void Categories()
 {
  var p=Page("Quản lý danh mục",("Mã","Id",null),("Tên danh mục","Name",null),("Số sản phẩm","ProductCount",null));
  refresh=()=>p.Grid.ItemsSource=Db.Query("SELECT c.Id,c.Name,COUNT(p.Id) ProductCount FROM Categories c LEFT JOIN Products p ON p.CategoryId=c.Id WHERE c.Name LIKE @q GROUP BY c.Id,c.Name ORDER BY c.Id DESC",Db.P("@q",Db.Pattern(p.Search.Text))).DefaultView;
  void Edit(DataRowView? row)
  {
   var d=new EditorWindow(this,row==null?"Thêm danh mục":"Sửa danh mục");d.AddText("name","Tên danh mục *",row?["Name"].ToString()??"");
   d.OnSave=()=>{string name=Rules.Required(d.Value("name"),"Tên danh mục",100);
    if(row==null)Db.Execute("INSERT INTO Categories(Name) VALUES(@n)",Db.P("@n",name));
    else Db.Execute("UPDATE Categories SET Name=@n WHERE Id=@id",Db.P("@n",name),Db.P("@id",RowId(row)));};
   if(d.ShowDialog()==true)refresh();
  }
  p.Bar.Children.Add(UI.Button("Thêm",()=>Edit(null)));p.Bar.Children.Add(UI.Button("Sửa",()=>Edit(UI.Selected(p.Grid))));
  p.Bar.Children.Add(UI.Button("Xóa",()=>{var r=UI.Selected(p.Grid);if(UI.Confirm("Xóa danh mục đã chọn?")){Db.Execute("DELETE FROM Categories WHERE Id=@id",Db.P("@id",RowId(r)));refresh();}}));refresh();
 }
 private void Products()
 {
  var p=Page("Quản lý sản phẩm",("Mã","Id",null),("SKU","SKU",null),("Sản phẩm","Name",null),("Danh mục","CategoryName",null),("Giá bán VND","Price","{0:#,##0.##}"),("Tồn kho","Stock",null));
  UI.AddPictureColumn(p.Grid);p.Grid.RowHeight=66;foreach(var column in p.Grid.Columns)column.MinWidth=75;p.Grid.Columns.First(c=>c.Header?.ToString()=="Sản phẩm").MinWidth=160;
  var preview=new StackPanel();preview.Children.Add(UI.Text("CẬN CẢNH SẢN PHẨM",12,true));var picture=Botanical.Picture("KKDB",190);preview.Children.Add(picture);var productName=UI.Text("Chọn một sản phẩm",19,true);var priceLabel=UI.Text("",18,true);var stockLabel=UI.Text("Ảnh tham khảo sản phẩm thật",13);preview.Children.Add(productName);preview.Children.Add(priceLabel);preview.Children.Add(stockLabel);preview.Children.Add(UI.Text("Dùng nút Chọn ảnh để thêm ảnh thực tế từ máy của bạn.",12));
  var previewCard=UI.Card(preview,"#EEF3E7");previewCard.Width=230;previewCard.Margin=new Thickness(12,12,0,0);DockPanel.SetDock(previewCard,Dock.Right);p.Panel.Children.Insert(p.Panel.Children.Count-1,previewCard);
  p.Grid.SelectionChanged+=(_,_)=>{if(p.Grid.SelectedItem is DataRowView selected){picture.Sku=selected["SKU"].ToString()!;productName.Text=selected["Name"].ToString();priceLabel.Text=$"{Convert.ToDecimal(selected["Price"]):#,##0.##} đ";stockLabel.Text=$"{selected["CategoryName"]} · Tồn kho: {selected["Stock"]}";}else{productName.Text="Chọn một sản phẩm";priceLabel.Text="";stockLabel.Text="Ảnh tham khảo sản phẩm thật";picture.Sku="KKDB";}};
  refresh=()=>p.Grid.ItemsSource=Db.Query("SELECT p.*,c.Name CategoryName FROM Products p JOIN Categories c ON c.Id=p.CategoryId WHERE p.Name LIKE @q OR p.SKU LIKE @q OR c.Name LIKE @q ORDER BY p.Id DESC",Db.P("@q",Db.Pattern(p.Search.Text))).DefaultView;
  void Edit(DataRowView? row)
  {
   var categories=Db.Query("SELECT Id,Name FROM Categories ORDER BY Name");if(categories.Rows.Count==0)throw new Exception("Hãy thêm danh mục trước.");
   var d=new EditorWindow(this,row==null?"Thêm sản phẩm":"Sửa sản phẩm");
   d.AddText("sku","SKU *",row?["SKU"].ToString()??"");d.AddText("name","Tên sản phẩm *",row?["Name"].ToString()??"");
   d.AddLookup("cat","Danh mục *",categories,row==null?null:Convert.ToInt32(row["CategoryId"]));
   d.AddText("price","Giá bán VND * (ví dụ 65000)",row==null?"":Convert.ToDecimal(row["Price"]).ToString("0.##",CultureInfo.InvariantCulture));
   d.AddText("stock","Số lượng tồn kho *",row?["Stock"].ToString()??"0");
   d.OnSave=()=>{
    var name=Rules.Required(d.Value("name"),"Tên sản phẩm",150);var sku=Rules.Required(d.Value("sku"),"SKU",30);
    var price=Rules.Price(d.Value("price"));var stock=Rules.Integer(d.Value("stock"),"Tồn kho");int cat=d.Id("cat");
    var ps=new[]{Db.P("@sku",sku),Db.P("@n",name),Db.P("@cat",cat),Db.Money("@price",price),Db.P("@stock",stock)};
    if(row==null)Db.Execute("INSERT INTO Products(SKU,Name,CategoryId,Price,Stock) VALUES(@sku,@n,@cat,@price,@stock)",ps);
    else {
     var args=ps.Concat(new[]{Db.P("@id",RowId(row)),Db.P("@old",row["Stock"])}).ToArray();
     if(Db.Execute("UPDATE Products SET SKU=@sku,Name=@n,CategoryId=@cat,Price=@price,Stock=@stock WHERE Id=@id AND Stock=@old",args)!=1)
      throw new Exception("Tồn kho vừa thay đổi hoặc sản phẩm đã xóa. Tải lại dữ liệu trước khi sửa.");
    }
   };
   if(d.ShowDialog()==true)refresh();
  }
  p.Bar.Children.Add(UI.Button("Thêm",()=>Edit(null)));p.Bar.Children.Add(UI.Button("Sửa",()=>Edit(UI.Selected(p.Grid))));
  p.Bar.Children.Add(UI.Button("Xóa",()=>{var r=UI.Selected(p.Grid);if(UI.Confirm("Xóa sản phẩm đã chọn?")){Db.Execute("DELETE FROM Products WHERE Id=@id",Db.P("@id",RowId(r)));refresh();}}));p.Bar.Children.Add(UI.Button("Chọn ảnh",()=>{var selected=UI.Selected(p.Grid);var sku=selected["SKU"].ToString()!;Botanical.ChoosePhoto(sku);refresh();if(p.Grid.ItemsSource is DataView rows)p.Grid.SelectedItem=rows.Cast<DataRowView>().FirstOrDefault(row=>row["SKU"].ToString()==sku);}));refresh();
 }
 private void Customers()
 {
  var p=Page("Quản lý khách hàng",("Mã","Id",null),("Họ tên","Name",null),("Điện thoại","Phone",null),("Email","Email",null),("Địa chỉ","Address",null));
  refresh=()=>p.Grid.ItemsSource=Db.Query("SELECT * FROM Customers WHERE Name LIKE @q OR Phone LIKE @q OR Email LIKE @q OR Address LIKE @q ORDER BY Id DESC",Db.P("@q",Db.Pattern(p.Search.Text))).DefaultView;
  void Edit(DataRowView? row)
  {
   var d=new EditorWindow(this,row==null?"Thêm khách hàng":"Sửa khách hàng");
   foreach(var f in new[]{("Name","Họ tên *"),("Phone","Số điện thoại *"),("Email","Email"),("Address","Địa chỉ")})d.AddText(f.Item1,f.Item2,row?[f.Item1].ToString()??"");
   d.OnSave=()=>{
    string name=Rules.Required(d.Value("Name"),"Họ tên",100),phone=Rules.Phone(d.Value("Phone")),email=Rules.Email(d.Value("Email")),address=d.Value("Address");
    if(address.Length>250)throw new Exception("Địa chỉ tối đa 250 ký tự.");
    var ps=new[]{Db.P("@n",name),Db.P("@p",phone),Db.P("@e",email),Db.P("@a",address)};
    if(row==null)Db.Execute("INSERT INTO Customers(Name,Phone,Email,Address) VALUES(@n,@p,@e,@a)",ps);
    else Db.Execute("UPDATE Customers SET Name=@n,Phone=@p,Email=@e,Address=@a WHERE Id=@id",ps.Concat(new[]{Db.P("@id",RowId(row))}).ToArray());
   };
   if(d.ShowDialog()==true)refresh();
  }
  p.Bar.Children.Add(UI.Button("Thêm",()=>Edit(null)));p.Bar.Children.Add(UI.Button("Sửa",()=>Edit(UI.Selected(p.Grid))));
  p.Bar.Children.Add(UI.Button("Xóa",()=>{var r=UI.Selected(p.Grid);if(UI.Confirm("Xóa khách hàng đã chọn?")){Db.Execute("DELETE FROM Customers WHERE Id=@id",Db.P("@id",RowId(r)));refresh();}}));refresh();
 }
 private void Orders()
 {
  var p=Page("Quản lý đơn hàng",("Mã đơn","Id",null),("Khách hàng","CustomerName",null),("Ngày tạo","CreatedAt","{0:dd/MM/yyyy HH:mm}"),("Trạng thái","Status",null),("Tổng VND","Total","{0:#,##0.##}"));
  p.Search.Width=180;
  var status=new ComboBox{Width=155,Margin=new Thickness(4),ItemsSource=new[]{"Tất cả"}.Concat(Store.Statuses),SelectedIndex=0};p.Bar.Children.Insert(1,status);
  refresh=()=>p.Grid.ItemsSource=Db.Query(@"SELECT o.Id,c.Name CustomerName,o.CreatedAt,o.Status,COALESCE(t.Total,0) Total FROM Orders o JOIN Customers c ON c.Id=o.CustomerId OUTER APPLY(SELECT SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice) Total FROM OrderItems i WHERE i.OrderId=o.Id)t WHERE (c.Name LIKE @q OR c.Phone LIKE @q OR CONVERT(nvarchar(20),o.Id) LIKE @q) AND (@s=N'Tất cả' OR o.Status=@s) ORDER BY o.Id DESC",Db.P("@q",Db.Pattern(p.Search.Text)),Db.P("@s",status.SelectedItem?.ToString()??"Tất cả")).DefaultView;
  status.SelectionChanged+=(_,_)=>UI.Safe(()=>refresh());
  p.Bar.Children.Add(UI.Button("Tạo đơn",()=>{ShowStoreFront();MarkPage("Cửa hàng");}));
  p.Bar.Children.Add(UI.Button("Chi tiết",()=>{
   var row=UI.Selected(p.Grid);var w=new Window{Owner=this,Title=$"Chi tiết đơn #{RowId(row)} · {row["Status"]}",Width=850,Height=480,WindowStartupLocation=WindowStartupLocation.CenterOwner};
   var panel=new DockPanel{Margin=new Thickness(20)};var caption=UI.Text($"Khách hàng: {row["CustomerName"]} | Tổng: {Convert.ToDecimal(row["Total"]):#,##0.##} VND",18,true);DockPanel.SetDock(caption,Dock.Top);panel.Children.Add(caption);
   var g=UI.Grid(("SKU","SKU",null),("Sản phẩm","Name",null),("Số lượng","Quantity",null),("Đơn giá","UnitPrice","{0:#,##0.##}"),("Thành tiền","Amount","{0:#,##0.##}"));
   g.ItemsSource=Db.Query("SELECT p.SKU,p.Name,i.Quantity,i.UnitPrice,CAST(i.Quantity AS decimal(18,0))*i.UnitPrice Amount FROM OrderItems i JOIN Products p ON p.Id=i.ProductId WHERE OrderId=@id",Db.P("@id",RowId(row))).DefaultView;panel.Children.Add(g);w.Content=panel;w.ShowDialog();
  }));
  p.Bar.Children.Add(UI.Button("Trạng thái",()=>{
   var row=UI.Selected(p.Grid);string current=row["Status"].ToString()!;var next=Store.Statuses.Where(s=>Store.CanMove(current,s)).ToArray();
   if(next.Length==0)throw new Exception("Đơn đã kết thúc, không thể chuyển trạng thái.");
   var w=new Window{Owner=this,Title=$"Trạng thái đơn #{RowId(row)}",Width=400,Height=260,WindowStartupLocation=WindowStartupLocation.CenterOwner};
   var form=new StackPanel{Margin=new Thickness(24)};form.Children.Add(UI.Text("Hiện tại: "+current));var cb=new ComboBox{ItemsSource=next,SelectedIndex=0};form.Children.Add(cb);
   form.Children.Add(UI.Button("Cập nhật",()=>{if(UI.Confirm("Chuyển sang "+cb.SelectedItem+"?")){Store.SetStatus(RowId(row),cb.SelectedItem.ToString()!);w.DialogResult=true;}}));w.Content=form;if(w.ShowDialog()==true)refresh();
  }));
  p.Bar.Children.Add(UI.Button("Xóa đơn hủy",()=>{var r=UI.Selected(p.Grid);if(UI.Confirm("Xóa vĩnh viễn đơn đã hủy và chi tiết?")){Store.DeleteCanceled(RowId(r));refresh();}}));refresh();
 }
 private void Dashboard()
 {
  body.Margin=new Thickness(28);refresh=Dashboard;body.Content=new StatisticsView(Dashboard);
 }
 private void ChangePassword()
 {
  var w=new Window{Owner=this,Title="Đổi mật khẩu admin",Width=460,Height=410,WindowStartupLocation=WindowStartupLocation.CenterOwner};var form=new StackPanel{Margin=new Thickness(24)};
  var old=new PasswordBox{Padding=new Thickness(8)};var pass=new PasswordBox{Padding=new Thickness(8)};var confirm=new PasswordBox{Padding=new Thickness(8)};
  foreach(var pair in new[]{("Mật khẩu hiện tại",old),("Mật khẩu mới ít nhất 10 ký tự",pass),("Nhập lại mật khẩu mới",confirm)}){form.Children.Add(UI.Text(pair.Item1));form.Children.Add(pair.Item2);}
  form.Children.Add(UI.Button("Lưu mật khẩu",()=>{if(pass.Password!=confirm.Password)throw new Exception("Mật khẩu nhập lại không khớp.");Auth.ChangePassword(old.Password,pass.Password);MessageBox.Show("Đã đổi mật khẩu.");w.Close();}));w.Content=form;w.ShowDialog();
 }
}
