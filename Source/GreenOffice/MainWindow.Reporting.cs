using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
namespace GreenOffice;

public partial class MainWindow
{
 private bool exportingReport;
 private async void ExportReport()
 {
  if (exportingReport) return;
  var save = new SaveFileDialog { Title = "Xuất báo cáo Word kèm ảnh chạy thực tế", FileName = "24880050_BaoCaoTienDo.docx", Filter = "Word document (*.docx)|*.docx", DefaultExt = ".docx", AddExtension = true, OverwritePrompt = true };
  if (save.ShowDialog(this) != true) return;
  exportingReport = true; IsHitTestVisible = false; var oldCursor = Cursor; Cursor = System.Windows.Input.Cursors.Wait;
  WindowState oldState = WindowState; double oldWidth = Width, oldHeight = Height;
  var photos = new Dictionary<string, string>(); string folder = Path.Combine(Path.GetDirectoryName(save.FileName)!, Path.GetFileNameWithoutExtension(save.FileName) + "_AnhMinhChung_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
  try
  {
   Directory.CreateDirectory(folder); WindowState = WindowState.Normal; Width = Math.Min(1120, SystemParameters.WorkArea.Width - 30); Height = Math.Min(820, SystemParameters.WorkArea.Height - 35); Activate();
   // Only SELECTs and visual capture are used. Export does not create orders or change stock/status.
   var connection = Db.Query("SELECT CONVERT(nvarchar(128),@@SERVERNAME) ServerName,DB_NAME() DatabaseName,SYSDATETIME() CheckedAt,(SELECT COUNT(*) FROM Products) Products,(SELECT COUNT(*) FROM Categories) Categories,(SELECT COUNT(*) FROM Customers) Customers,(SELECT COUNT(*) FROM Orders) Orders").Rows[0];
   await CaptureWindow("SHOT_DATABASE", ConnectionWindow(connection), folder, photos);
   Products(); MarkPage("Sản phẩm"); await Capture("SHOT_PRODUCTS", body, folder, photos);
   Categories(); MarkPage("Danh mục"); await Capture("SHOT_CATEGORIES", body, folder, photos);
   Customers(); MarkPage("Khách hàng"); await Capture("SHOT_CUSTOMERS", body, folder, photos);
   await CaptureWindow("SHOT_CART", new StoreCartWindow(this, cart), folder, photos);
   Orders(); MarkPage("Đơn hàng"); await Capture("SHOT_ORDERS", body, folder, photos);
   await CaptureWindow("SHOT_ORDER_DETAIL", OrderEvidenceWindow(), folder, photos);
   Dashboard(); MarkPage("Thống kê"); var stats = (StatisticsView)body.Content;
   foreach (var key in new[] { "SHOT_PIE", "SHOT_COLUMN", "SHOT_LINE" }) await Capture(key, stats.SelectForEvidence(key), folder, photos);
   string status = $"Ảnh được xuất từ giao diện WPF đang chạy; dữ liệu đọc từ SQL Server {connection["ServerName"]}, database {connection["DatabaseName"]}. Thời điểm xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}.";
   ReportDocx.Create(save.FileName, photos, status);
   File.WriteAllText(Path.Combine(folder, "NGUON_ANH.txt"), status + "\nẢnh xuất bằng RenderTargetBitmap từ giao diện thực của ứng dụng. Không thêm dữ liệu mẫu, không tự sửa database khi xuất.\nCác màn hình được đọc lần lượt; ảnh phản ánh dữ liệu tại từng thời điểm chụp.");
   MessageBox.Show(this, $"Đã xuất báo cáo Word có đủ {photos.Count} ảnh giao diện.\n\n" + save.FileName + "\n\nẢnh PNG gốc:\n" + folder + "\n\nNếu cần định dạng .doc: mở Word, chọn Save As > Word 97–2003 Document (*.doc).", "Xuất báo cáo thành công", MessageBoxButton.OK, MessageBoxImage.Information);
  }
  catch (Exception ex) { UI.Safe(() => throw new Exception("Chưa xuất được báo cáo đầy đủ. " + ex.Message)); }
  finally
  {
   Width = oldWidth; Height = oldHeight; WindowState = oldState; IsHitTestVisible = true; Cursor = oldCursor; exportingReport = false;
  }
 }
 private async Task CaptureWindow(string key, Window window, string folder, Dictionary<string, string> photos)
 {
  try { window.Owner = this; window.IsHitTestVisible = false; window.ShowActivated = false; window.Show(); await Capture(key, (FrameworkElement)window.Content, folder, photos); }
  finally { window.Close(); }
 }
 private async Task Capture(string key, FrameworkElement element, string folder, Dictionary<string, string> photos)
 {
  await Dispatcher.InvokeAsync(() => { UpdateLayout(); element.UpdateLayout(); }, DispatcherPriority.ApplicationIdle);
  await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render);
  if (element.ActualWidth <= 1 || element.ActualHeight <= 1) throw new IOException("Không lấy được kích thước giao diện: " + key);
  const double scale = 1.5;
  var size = new Rect(0, 0, element.ActualWidth, element.ActualHeight); var visual = new DrawingVisual();
  using (var drawing = visual.RenderOpen())
  {
   drawing.DrawRectangle(Window.GetWindow(element)?.Background ?? Brushes.White, null, size);
   drawing.DrawRectangle(new VisualBrush(element) { ViewboxUnits = BrushMappingMode.Absolute, Viewbox = size, Stretch = Stretch.Fill }, null, size);
  }
  var bitmap = new RenderTargetBitmap((int)Math.Ceiling(element.ActualWidth * scale), (int)Math.Ceiling(element.ActualHeight * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32); bitmap.Render(visual); bitmap.Freeze();
  var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap)); string path = Path.Combine(folder, key + ".png"); using (var file = File.Create(path)) encoder.Save(file); photos.Add(key, path);
 }
 private Window ConnectionWindow(DataRow row)
 {
  var content = new StackPanel { Margin = new Thickness(26) }; content.Children.Add(UI.Text("Kết nối database server", 25, true)); content.Children.Add(UI.Text("Truy vấn vừa thực hiện thành công từ ứng dụng", 14));
  foreach (var pair in new[] { ("Server", row["ServerName"].ToString()), ("Database", row["DatabaseName"].ToString()), ("Thời điểm kiểm tra", Convert.ToDateTime(row["CheckedAt"]).ToString("dd/MM/yyyy HH:mm:ss")), ("Số bản ghi", $"{row["Products"]} sản phẩm, {row["Categories"]} danh mục, {row["Customers"]} khách hàng, {row["Orders"]} đơn hàng") }) content.Children.Add(UI.Text(pair.Item1 + ": " + pair.Item2, 15, true));
  content.Children.Add(UI.Text("Dữ liệu đọc qua Microsoft.Data.SqlClient và database.config. Các giá trị trên là kết quả SELECT tại thời điểm xuất.", 12));
  return new Window { Title = "GreenOffice | Xác minh SQL Server", Width = 800, Height = 390, Content = content, WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false };
 }
 private Window OrderEvidenceWindow()
 {
  var row = Db.Query(@"SELECT TOP(1) o.Id,c.Name CustomerName,o.CreatedAt,o.Status,COALESCE((SELECT SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice) FROM OrderItems i WHERE i.OrderId=o.Id),0) Total FROM Orders o JOIN Customers c ON c.Id=o.CustomerId ORDER BY o.Id DESC");
  var panel = new DockPanel { Margin = new Thickness(24) };
  var title = UI.Text("Chi tiết đơn hàng và theo dõi trạng thái", 22, true); DockPanel.SetDock(title, Dock.Top); panel.Children.Add(title);
  if (row.Rows.Count == 0) panel.Children.Add(UI.Text("Chưa có đơn hàng trong database. Tạo một đơn trong ứng dụng rồi xuất báo cáo lại để có minh chứng chi tiết.", 16));
  else
  {
   var r = row.Rows[0]; string current = r["Status"].ToString()!; string[] next = Store.Statuses.Where(s => Store.CanMove(current, s)).ToArray();
   foreach (string text in new[] { $"Đơn #{r["Id"]} — Khách hàng: {r["CustomerName"]}", $"Ngày tạo: {Convert.ToDateTime(r["CreatedAt"]):dd/MM/yyyy HH:mm} — Tổng: {Convert.ToDecimal(r["Total"]):#,##0.##} đ", "Trạng thái hiện tại: " + current, "Có thể chuyển tiếp: " + (next.Length == 0 ? "Đơn đã kết thúc" : string.Join(", ", next)) }) { var label = UI.Text(text, 13); DockPanel.SetDock(label, Dock.Top); panel.Children.Add(label); }
   var grid = UI.Grid(("SKU", "SKU", null), ("Sản phẩm", "Name", null), ("Số lượng", "Quantity", null), ("Đơn giá", "UnitPrice", "{0:#,##0.##}"), ("Thành tiền", "Amount", "{0:#,##0.##}"));
   grid.ItemsSource = Db.Query("SELECT p.SKU,p.Name,i.Quantity,i.UnitPrice,CAST(i.Quantity AS decimal(18,0))*i.UnitPrice Amount FROM OrderItems i JOIN Products p ON p.Id=i.ProductId WHERE i.OrderId=@id", Db.P("@id", r["Id"])).DefaultView; panel.Children.Add(grid);
  }
  return new Window { Title = "GreenOffice | Đơn hàng thực tế", Width = 920, Height = Math.Min(520, SystemParameters.WorkArea.Height - 40), Content = panel, WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false };
 }
}
