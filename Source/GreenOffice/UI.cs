using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Automation;
using Microsoft.Data.SqlClient;
namespace GreenOffice;
public static class UI
{
 public static TextBlock Text(string text,int size=14,bool bold=false) => new(){Text=text,FontSize=size,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,Margin=new Thickness(0,6,0,6),TextWrapping=TextWrapping.Wrap};
 public static Button Button(string label,Action action)
 {
  var b=new Button{Content=label};
  if(label.StartsWith("Thêm")||label.StartsWith("Lưu")||label=="Tạo đơn"||label=="Đăng nhập") Primary(b);
  if(label.StartsWith("Xóa")){b.Background=Botanical.Brush("#F9EAE5");b.Foreground=Botanical.Brush("#A64732");}b.Click+=(_,_)=>Safe(action);return b;
 }
 public static Button Primary(Button button){button.Background=Botanical.Brush("#234F3C");button.Foreground=Brushes.White;button.BorderBrush=button.Background;return button;}
 public static Button Quiet(Button button){button.Background=Brushes.Transparent;button.BorderThickness=new Thickness(0);return button;}
 public static TextBlock Icon(string glyph,int size=18)=>new(){Text=glyph,FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=size,VerticalAlignment=VerticalAlignment.Center};
 public static void WithIcon(Button button,string glyph,string label)
 {
  var content=new StackPanel{Orientation=Orientation.Horizontal};var icon=Icon(glyph,16);icon.Margin=new Thickness(0,0,9,0);content.Children.Add(icon);content.Children.Add(new TextBlock{Text=label,VerticalAlignment=VerticalAlignment.Center});button.Content=content;AutomationProperties.SetName(button,label);
 }
 public static FrameworkElement SearchField(TextBox box,string placeholder)
 {
  var grid=new System.Windows.Controls.Grid();box.Margin=new Thickness(0);box.Padding=new Thickness(42,12,12,12);grid.Children.Add(box);
  var icon=Icon("\uE721",16);icon.IsHitTestVisible=false;icon.Foreground=Botanical.Brush("#7A8973");icon.Margin=new Thickness(15,0,0,0);icon.HorizontalAlignment=HorizontalAlignment.Left;grid.Children.Add(icon);
  var hint=new TextBlock{Text=placeholder,Foreground=Botanical.Brush("#8A9483"),Margin=new Thickness(42,0,12,0),VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false,TextTrimming=TextTrimming.CharacterEllipsis};grid.Children.Add(hint);
  void Update()=>hint.Visibility=string.IsNullOrEmpty(box.Text)?Visibility.Visible:Visibility.Collapsed;
  box.TextChanged+=(_,_)=>Update();Update();AutomationProperties.SetName(box,placeholder);return grid;
 }
 public static Border Round(UIElement child,double radius=14)
 {
  var frame=new Border{Child=child,CornerRadius=new CornerRadius(radius),ClipToBounds=true};frame.SizeChanged+=(_,_)=>frame.Clip=new RectangleGeometry(new Rect(0,0,frame.ActualWidth,frame.ActualHeight),radius,radius);return frame;
 }
 public static void Safe(Action action)
 {
  try { action(); }
  catch(SqlException ex) when(ex.Number is 2601 or 2627) { MessageBox.Show("Mã sản phẩm, tên danh mục hoặc số điện thoại đã tồn tại.","Dữ liệu trùng",MessageBoxButton.OK,MessageBoxImage.Warning); }
  catch(SqlException ex) when(ex.Number==547) { MessageBox.Show("Dữ liệu đang được tham chiếu hoặc vi phạm ràng buộc. Không thể xóa danh mục có sản phẩm, khách hàng có đơn hàng hoặc sản phẩm đã bán.","Ràng buộc dữ liệu",MessageBoxButton.OK,MessageBoxImage.Warning); }
  catch(SqlException ex) { MessageBox.Show("Không thực hiện được thao tác database. Kiểm tra SQL Server và database.config.\nChi tiết: "+ex.Message,"SQL Server",MessageBoxButton.OK,MessageBoxImage.Warning); }
  catch(Exception ex) { MessageBox.Show(ex.Message,"Thông báo",MessageBoxButton.OK,MessageBoxImage.Warning); }
 }
 public static DataGrid Grid(params (string Header,string Property,string? Format)[] cols)
 {
  var grid=new DataGrid{Margin=new Thickness(0,10,0,0)};
  foreach(var col in cols)
  {
   var bind=new Binding(col.Property);if(col.Format!=null)bind.StringFormat=col.Format;
   grid.Columns.Add(new DataGridTextColumn{Header=col.Header,Binding=bind,Width=new DataGridLength(1,DataGridLengthUnitType.Star)});
  }
  return grid;
 }
 public static Border Card(UIElement content,string background="#FFFFFF")=>new(){Child=content,Background=Botanical.Brush(background),CornerRadius=new CornerRadius(14),Padding=new Thickness(20),Margin=new Thickness(0,0,12,12),BorderBrush=Botanical.Brush("#E3E9DF"),BorderThickness=new Thickness(1)};
 public static void AddPictureColumn(DataGrid grid)
 {
  var factory=new FrameworkElementFactory(typeof(PhotoView));factory.SetValue(FrameworkElement.HeightProperty,44.0);factory.SetValue(FrameworkElement.WidthProperty,48.0);factory.SetBinding(PhotoView.SkuProperty,new Binding("SKU"));
  grid.Columns.Insert(0,new DataGridTemplateColumn{Header="Ảnh",Width=new DataGridLength(72),CellTemplate=new DataTemplate{VisualTree=factory},CanUserSort=false});
 }
 public static bool Confirm(string message) => MessageBox.Show(message,"Xác nhận",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes;
 public static DataRowView Selected(DataGrid grid) => grid.SelectedItem as DataRowView ?? throw new Exception("Hãy chọn một dòng trước.");
 public static ComboBox Lookup(DataTable dt,int? selected=null)
 {
  var cb=new ComboBox{ItemsSource=dt.DefaultView,DisplayMemberPath="Name",SelectedValuePath="Id",MinWidth=180};
  if(selected!=null)cb.SelectedValue=selected; else if(dt.Rows.Count>0)cb.SelectedIndex=0;
  return cb;
 }
}
public class EditorWindow:Window
{
 private readonly StackPanel form=new();
 private readonly Dictionary<string,Control> fields=new();
 public EditorWindow(Window owner,string title)
 {
  Owner=owner;Title=title;Width=500;Height=Math.Min(670,SystemParameters.WorkArea.Height-35);MinHeight=400;WindowStartupLocation=WindowStartupLocation.CenterOwner;
  var dock=new DockPanel{Margin=new Thickness(26)};var titleBlock=UI.Text(title,24,true);DockPanel.SetDock(titleBlock,Dock.Top);dock.Children.Add(titleBlock);
  var bar=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
  bar.Children.Add(UI.Button("Lưu",()=>{OnSave?.Invoke();DialogResult=true;}));bar.Children.Add(UI.Button("Hủy",()=>Close()));
  DockPanel.SetDock(bar,Dock.Bottom);dock.Children.Add(bar);
  var help=UI.Text("Điền thông tin bên dưới. Các mục có dấu * là bắt buộc.",13);help.Foreground=Botanical.Brush("#788570");DockPanel.SetDock(help,Dock.Top);dock.Children.Add(help);
  dock.Children.Add(new ScrollViewer{Content=form,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Margin=new Thickness(0,12,0,12),Padding=new Thickness(0,0,8,0)});Content=dock;
 }
 public Action? OnSave{get;set;}
 public void AddText(string key,string label,string value="")
 {
  form.Children.Add(UI.Text(label));var box=new TextBox{Text=value};fields[key]=box;form.Children.Add(box);
 }
 public void AddLookup(string key,string label,DataTable options,int? selected=null)
 {
  form.Children.Add(UI.Text(label));var cb=UI.Lookup(options,selected);fields[key]=cb;form.Children.Add(cb);
 }
 public string Value(string key)=>((TextBox)fields[key]).Text.Trim();
 public int Id(string key)=>((ComboBox)fields[key]).SelectedValue is int id?id:throw new Exception("Vui lòng chọn danh mục.");
}
public class LoginWindow:Window
{
 public LoginWindow()
 {
  Title="GreenOffice | Đăng nhập";Width=1000;Height=Math.Min(680,SystemParameters.WorkArea.Height-35);MinWidth=850;MinHeight=580;WindowStartupLocation=WindowStartupLocation.CenterScreen;Background=Brushes.White;
  var layout=new System.Windows.Controls.Grid();layout.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.1,GridUnitType.Star)});layout.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
  var welcome=new StackPanel{Margin=new Thickness(34,26,34,26)};var brand=UI.Text("GreenOffice",26);brand.FontFamily=new FontFamily("Georgia");welcome.Children.Add(brand);
  var slogan=UI.Text("Chăm chút góc xanh.\nĐón ngày mới an lành.",30);slogan.FontFamily=new FontFamily("Georgia");slogan.LineHeight=40;slogan.Margin=new Thickness(0,18,0,24);welcome.Children.Add(slogan);
  var photo=Botanical.Picture("HERO",250);photo.Stretch=Stretch.UniformToFill;welcome.Children.Add(UI.Round(photo,16));var caption=UI.Text("CÂY XANH & KHÔNG GIAN LÀM VIỆC",10,true);caption.Margin=new Thickness(0,24,0,6);caption.Foreground=Botanical.Brush("#6B7E5F");welcome.Children.Add(caption);
  var left=new Border{Background=Botanical.Brush("#EBF0E5"),Child=new ScrollViewer{Content=welcome,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled}};layout.Children.Add(left);
  var form=new StackPanel{Margin=new Thickness(42),VerticalAlignment=VerticalAlignment.Center};var tag=UI.Text("KHÔNG GIAN QUẢN TRỊ",10,true);tag.Foreground=Botanical.Brush("#75866B");form.Children.Add(tag);var heading=UI.Text("Chào mừng trở lại",28);heading.FontFamily=new FontFamily("Georgia");form.Children.Add(heading);var intro=UI.Text("Đăng nhập để chăm sóc cửa hàng của bạn.",14);intro.Foreground=Botanical.Brush("#788570");intro.Margin=new Thickness(0,4,0,24);form.Children.Add(intro);
  form.Children.Add(UI.Text("Tên đăng nhập"));var user=new TextBox{Text="admin"};form.Children.Add(user);form.Children.Add(UI.Text("Mật khẩu"));var password=new PasswordBox();form.Children.Add(password);
  var login=UI.Button("Đăng nhập",()=>{if(!Auth.Login(user.Text,password.Password))throw new Exception("Tên đăng nhập hoặc mật khẩu không đúng.");DialogResult=true;});login.IsDefault=true;login.Margin=new Thickness(0,18,0,18);login.Padding=new Thickness(18,14,18,14);form.Children.Add(login);var note=UI.Text("GreenOffice · Phiên bản quản lý cửa hàng\nMSSV 24880050",12);note.Foreground=Botanical.Brush("#839078");form.Children.Add(note);
  System.Windows.Controls.Grid.SetColumn(form,1);layout.Children.Add(form);Content=layout;Loaded+=(_,_)=>password.Focus();
 }
}
