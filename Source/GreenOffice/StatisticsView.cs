using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace GreenOffice;

public sealed record ChartPoint(string Label, decimal Value);
public enum SalesChartKind { Pie, Column, Line }

// Native WPF charts. Every value is read from SQL Server; no sample points are injected.
public sealed class SalesChart : FrameworkElement
{
 private readonly SalesChartKind kind;
 private readonly IReadOnlyList<ChartPoint> points;
 private readonly bool money;
 private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
 private static readonly string[] Palette = { "#315B42", "#92AC7C", "#D1B677", "#7896A1", "#B98E72", "#A69DB1", "#9CA89B" };
 public SalesChart(SalesChartKind kind, IReadOnlyList<ChartPoint> points, bool money)
 {
  this.kind = kind; this.points = points; this.money = money; Height = 270; MinWidth = 300;
  ToolTip = string.Join("\n", points.Select(p => $"{p.Label}: {p.Value.ToString("N0", Vi)} {(money ? "đ" : "sản phẩm")}"));
  System.Windows.Automation.AutomationProperties.SetName(this, ToolTip.ToString());
 }
 private FormattedText Label(string text, double size = 12, string color = "#6D7D67", bool bold = false, double width = 1000)
 {
  var type = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, bold ? FontWeights.SemiBold : FontWeights.Normal, FontStretches.Normal);
  return new FormattedText(text, Vi, FlowDirection.LeftToRight, type, size, Botanical.Brush(color), VisualTreeHelper.GetDpi(this).PixelsPerDip) { MaxTextWidth = Math.Max(1, width), Trimming = TextTrimming.CharacterEllipsis, MaxLineCount = 1 };
 }
 private void Text(DrawingContext dc, string text, double x, double y, double size = 12, string color = "#6D7D67", bool bold = false, double width = 1000)
  => dc.DrawText(Label(text, size, color, bold, width), new Point(x, y));
 private static string Compact(double value)
 {
  if (value >= 1_000_000_000) return (value / 1_000_000_000).ToString("0.#", Vi) + " tỷ";
  if (value >= 1_000_000) return (value / 1_000_000).ToString("0.#", Vi) + " tr";
  if (value >= 1_000) return (value / 1_000).ToString("0.#", Vi) + " nghìn";
  return value.ToString("0.#", Vi);
 }
 protected override void OnRender(DrawingContext dc)
 {
  base.OnRender(dc); dc.DrawRectangle(Brushes.White, null, new Rect(RenderSize));
  if (ActualWidth < 100 || ActualHeight < 80) return;
  if (points.Count == 0 || (kind != SalesChartKind.Line && points.All(p => p.Value <= 0)))
  {
   var text = Label("Chưa có dữ liệu từ đơn hàng Hoàn thành", 16, "#7E8D75"); dc.DrawText(text, new Point(Math.Max(12, (ActualWidth - text.Width) / 2), ActualHeight / 2 - 12)); return;
  }
  if (kind == SalesChartKind.Pie) DrawPie(dc); else DrawAxes(dc);
 }
 private void DrawPie(DrawingContext dc)
 {
  var data = points.Where(p => p.Value > 0).Take(6).ToList();
  if (points.Count(p => p.Value > 0) > 6) data.Add(new ChartPoint("Danh mục khác", points.Where(p => p.Value > 0).Skip(6).Sum(p => p.Value)));
  decimal total = data.Sum(p => p.Value); if (total <= 0) return;
  double radius = Math.Min(106, ActualHeight * 0.39), cx = ActualWidth * 0.28, cy = ActualHeight / 2, angle = -90;
  for (int i = 0; i < data.Count; i++)
  {
   var color = Botanical.Brush(Palette[i % Palette.Length]); double sweep = (double)(data[i].Value / total) * 360;
   if (data.Count == 1) dc.DrawEllipse(color, new Pen(Brushes.White, 2), new Point(cx, cy), radius, radius);
   else
   {
    double a = angle * Math.PI / 180, b = (angle + sweep) * Math.PI / 180;
    var geometry = new StreamGeometry();
    using (var g = geometry.Open()) { g.BeginFigure(new Point(cx, cy), true, true); g.LineTo(new Point(cx + radius * Math.Cos(a), cy + radius * Math.Sin(a)), true, false); g.ArcTo(new Point(cx + radius * Math.Cos(b), cy + radius * Math.Sin(b)), new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise, true, false); }
    geometry.Freeze(); dc.DrawGeometry(color, new Pen(Brushes.White, 2), geometry);
   }
   double lx = ActualWidth * 0.53, ly = 16 + i * 32;
   dc.DrawRoundedRectangle(color, null, new Rect(lx, ly + 4, 10, 10), 3, 3);
   Text(dc, data[i].Label, lx + 19, ly, 12, "#344E3B", false, ActualWidth - lx - 102);
   Text(dc, (data[i].Value / total * 100).ToString("0.#", Vi) + "%", ActualWidth - 76, ly, 12, "#234F3C", true, 70);
   angle += sweep;
  }
  Text(dc, "Tổng: " + total.ToString("N0", Vi) + " đ", ActualWidth * 0.53, 244, 12, "#234F3C", true, ActualWidth * 0.45);
 }
 private void DrawAxes(DrawingContext dc)
 {
  double left = 72, top = 30, right = ActualWidth - 25, bottom = ActualHeight - 48, width = right - left, height = bottom - top;
  double actualMax = Math.Max(0, (double)points.Max(p => p.Value));
  double basis = actualMax == 0 ? 1 : Math.Pow(10, Math.Floor(Math.Log10(actualMax)));
  double max = actualMax == 0 ? 1 : Math.Ceiling(actualMax / basis) * basis;
  if (!money) max = Math.Max(1, Math.Ceiling(max / 4) * 4);
  var gridPen = new Pen(Botanical.Brush("#E7EDDF"), 1); var green = Botanical.Brush("#426F4D");
  Text(dc, money ? "VND" : "Số sản phẩm", 0, 3, 11);
  if (actualMax == 0) Text(dc, "Chưa có doanh thu trong khoảng thời gian này", left + 8, 5, 11, "#8B957E", false, width - 10);
  for (int tick = 0; tick <= 4; tick++)
  {
   double y = bottom - height * tick / 4; dc.DrawLine(gridPen, new Point(left, y), new Point(right, y));
   Text(dc, Compact(max * tick / 4), 0, y - 8, 11, "#859078", false, left - 8);
  }
  if (kind == SalesChartKind.Column)
  {
   double slot = width / points.Count, barWidth = Math.Min(64, slot * 0.50);
   for (int i = 0; i < points.Count; i++)
   {
    double value = (double)points[i].Value, x = left + slot * (i + 0.5), h = height * value / max;
    dc.DrawRoundedRectangle(Botanical.Brush(Palette[i % Palette.Length]), null, new Rect(x - barWidth / 2, bottom - h, barWidth, h), 4, 4);
    var v = Label(points[i].Value.ToString("N0", Vi), 12, "#315B42", true); dc.DrawText(v, new Point(x - v.Width / 2, bottom - h - 23));
    var label = Label(points[i].Label, 11, "#6D7D67", false, slot - 8); dc.DrawText(label, new Point(x - label.Width / 2, bottom + 12));
   }
  }
  else
  {
   var vertices = points.Select((p, i) => new Point(left + width * i / Math.Max(1, points.Count - 1), bottom - height * (double)p.Value / max)).ToArray();
   if (vertices.Length > 1)
   {
    var area = new StreamGeometry(); using (var g = area.Open()) { g.BeginFigure(new Point(vertices[0].X, bottom), true, true); foreach (var v in vertices) g.LineTo(v, true, false); g.LineTo(new Point(vertices[^1].X, bottom), true, false); }
    area.Freeze(); dc.DrawGeometry(Botanical.Brush("#ECF2E6"), null, area);
    for (int i = 1; i < vertices.Length; i++) dc.DrawLine(new Pen(green, 3), vertices[i - 1], vertices[i]);
   }
   for (int i = 0; i < vertices.Length; i++)
   {
    var v = vertices[i]; dc.DrawEllipse(Brushes.White, new Pen(green, 2.5), v, 4.5, 4.5);
    var value = Label(Compact((double)points[i].Value), 11, "#315B42", true); dc.DrawText(value, new Point(Math.Clamp(v.X - value.Width / 2, left, right - value.Width), v.Y - 24));
    var label = Label(points[i].Label, 11); dc.DrawText(label, new Point(Math.Clamp(v.X - label.Width / 2, left - 10, right - label.Width), bottom + 12));
   }
  }
 }
}

public sealed class StatisticsView : UserControl
{
 private readonly TabControl tabs = new() { Margin = new Thickness(0, 8, 0, 0) };
 private readonly Dictionary<string, (TabItem Tab, FrameworkElement View)> evidence = new();
 public StatisticsView(Action reload)
 {
  var panel = new StackPanel(); var header = new DockPanel(); var refresh = UI.Button("Cập nhật thống kê", reload); DockPanel.SetDock(refresh, Dock.Right); header.Children.Add(refresh); header.Children.Add(UI.Text("Thống kê cửa hàng", 27, true)); panel.Children.Add(header);
  var note = UI.Text("Doanh thu và số lượng bán chỉ tính các đơn Hoàn thành. Giá trị đọc trực tiếp từ SQL Server.", 13); note.Foreground = Botanical.Brush("#78886D"); panel.Children.Add(note);
  var metrics = Db.Query(@"SELECT (SELECT COUNT(*) FROM Products) Products,(SELECT COUNT(*) FROM Customers) Customers,(SELECT COUNT(*) FROM Orders) Orders,(SELECT COUNT(*) FROM Orders WHERE Status NOT IN(N'Hoàn thành',N'Đã hủy')) ActiveOrders,COALESCE((SELECT SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice) FROM OrderItems i JOIN Orders o ON o.Id=i.OrderId WHERE o.Status=N'Hoàn thành'),0) Revenue").Rows[0];
  var summary = new System.Windows.Controls.Primitives.UniformGrid { Columns = 3, Margin = new Thickness(0, 6, 0, 10) };
  void Metric(string name, string value, string detail) { var s = new StackPanel(); s.Children.Add(UI.Text(name, 11, true)); s.Children.Add(UI.Text(value, 26, true)); s.Children.Add(UI.Text(detail, 12)); summary.Children.Add(UI.Card(s)); }
  Metric("DOANH THU", Convert.ToDecimal(metrics["Revenue"]).ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ", "Từ đơn đã hoàn thành, toàn thời gian");
  Metric("ĐƠN HÀNG", metrics["Orders"].ToString()!, metrics["ActiveOrders"] + " đơn đang xử lý");
  Metric("DỮ LIỆU CỬA HÀNG", metrics["Products"] + " sản phẩm", metrics["Customers"] + " khách hàng"); panel.Children.Add(summary);
  var pie = Points(Db.Query(@"SELECT c.Name Label,SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice) Value FROM OrderItems i JOIN Orders o ON o.Id=i.OrderId JOIN Products p ON p.Id=i.ProductId JOIN Categories c ON c.Id=p.CategoryId WHERE o.Status=N'Hoàn thành' GROUP BY c.Id,c.Name ORDER BY Value DESC"));
  var columns = Points(Db.Query(@"SELECT TOP(6) p.Name Label,SUM(CAST(i.Quantity AS bigint)) Value FROM OrderItems i JOIN Orders o ON o.Id=i.OrderId JOIN Products p ON p.Id=i.ProductId WHERE o.Status=N'Hoàn thành' GROUP BY p.Id,p.Name ORDER BY Value DESC,p.Name"));
  var months = Points(Db.Query(@"WITH Months AS (SELECT DATEADD(month,v.n-5,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1)) MonthStart FROM (VALUES(0),(1),(2),(3),(4),(5)) v(n)) SELECT CONVERT(char(7),m.MonthStart,120) Label,COALESCE(SUM(CAST(i.Quantity AS decimal(18,0))*i.UnitPrice),0) Value FROM Months m LEFT JOIN Orders o ON o.CreatedAt>=m.MonthStart AND o.CreatedAt<DATEADD(month,1,m.MonthStart) AND o.Status=N'Hoàn thành' LEFT JOIN OrderItems i ON i.OrderId=o.Id GROUP BY m.MonthStart ORDER BY m.MonthStart"));
  AddChart("SHOT_PIE", "Biểu đồ bánh", "Tỷ trọng doanh thu theo danh mục", "Thành phần nào chiếm tỷ trọng bao nhiêu? Tính trên toàn bộ đơn Hoàn thành.", new SalesChart(SalesChartKind.Pie, pie, true));
  AddChart("SHOT_COLUMN", "Biểu đồ cột", "So sánh số lượng sản phẩm đã bán", "Đối tượng nào nhiều hơn, ít hơn? Tối đa 6 sản phẩm bán nhiều nhất, toàn thời gian.", new SalesChart(SalesChartKind.Column, columns, false));
  AddChart("SHOT_LINE", "Biểu đồ đường", "Doanh thu trong 6 tháng gần nhất", "Giá trị thay đổi thế nào theo thời gian? Nhóm theo tháng tạo đơn của đơn đã Hoàn thành; tháng trống bằng 0.", new SalesChart(SalesChartKind.Line, months, true));
  var low = UI.Grid(("SKU", "SKU", null), ("Sản phẩm", "Name", null), ("Tồn kho", "Stock", null)); low.Height = 270; low.ItemsSource = Db.Query("SELECT SKU,Name,Stock FROM Products WHERE Stock<=5 ORDER BY Stock,Name").DefaultView; tabs.Items.Add(new TabItem { Header = "Tồn kho thấp", Content = low });
  panel.Children.Add(tabs); Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
 }
 private static List<ChartPoint> Points(DataTable data) => data.Rows.Cast<DataRow>().Select(r => new ChartPoint(r["Label"].ToString()!, Convert.ToDecimal(r["Value"]))).ToList();
 private void AddChart(string key, string tabName, string title, string note, SalesChart chart)
 {
  var content = new StackPanel(); content.Children.Add(UI.Text(title, 20, true)); var sub = UI.Text(note, 12); sub.Foreground = Botanical.Brush("#7C8973"); content.Children.Add(sub); content.Children.Add(chart); var card = UI.Card(content); card.Margin = new Thickness(0); card.MinHeight = 365;
  var tab = new TabItem { Header = tabName, Content = card }; tabs.Items.Add(tab); evidence.Add(key, (tab, card));
 }
 public FrameworkElement SelectForEvidence(string key)
 {
  var entry = evidence[key]; tabs.SelectedItem = entry.Tab; UpdateLayout(); return entry.View;
 }
}
