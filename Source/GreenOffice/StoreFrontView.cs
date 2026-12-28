using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
namespace GreenOffice;

public sealed class StoreFrontView : UserControl
{
 private readonly ShoppingCart cart;
 private readonly Action openCart;
 private readonly Action openProducts;
 private readonly TextBox search = new() { ToolTip = "Tìm theo tên sản phẩm hoặc SKU" };
 private readonly ComboBox sort = new() { Width = 180, ItemsSource = new[] { "Gợi ý cho bạn", "Giá tăng dần", "Giá giảm dần", "Tên A–Z" }, SelectedIndex = 0 };
 private readonly CheckBox favoritesOnly = new() { Content = "Đã yêu thích", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(20, 0, 12, 0) };
 private readonly WrapPanel cards = new();
 private readonly WrapPanel categoryBar = new();
 private readonly TextBlock count = UI.Text("", 13);
 private readonly StackPanel empty = new() { Margin = new Thickness(25, 40, 25, 40), HorizontalAlignment = HorizontalAlignment.Center };
 private readonly TextBlock notice = UI.Text("", 13);
 private readonly Border toast;
 private readonly ScrollViewer scroll = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
 private readonly HashSet<string> favorites = new(StringComparer.OrdinalIgnoreCase);
 private readonly List<(Button Button, int? Category)> categoryButtons = new();
 private List<CatalogProduct> products = new();
 private int? selectedCategory;
 private readonly string favoritesFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GreenOffice24880050", "favorites.json");

 public StoreFrontView(ShoppingCart cart, Action openCart, Action openProducts)
 {
  this.cart = cart; this.openCart = openCart; this.openProducts = openProducts;
  try { if (File.Exists(favoritesFile)) foreach (var sku in JsonSerializer.Deserialize<string[]>(File.ReadAllText(favoritesFile)) ?? Array.Empty<string>()) favorites.Add(sku); }
  catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
  var page = new StackPanel { Margin = new Thickness(32, 24, 16, 36), MaxWidth = 1400 };

  var hero = new Grid { Background = Botanical.Brush("#EAF0E4"), MinHeight = 308 };
  hero.ColumnDefinitions.Add(new() { Width = new GridLength(1.12, GridUnitType.Star) });
  hero.ColumnDefinitions.Add(new() { Width = new GridLength(1, GridUnitType.Star) });
  var copy = new StackPanel { Margin = new Thickness(34, 22, 24, 22), VerticalAlignment = VerticalAlignment.Center };
  var kicker = UI.Text("SỐNG XANH TỪ NHỮNG ĐIỀU NHỎ", 10, true); kicker.Foreground = Botanical.Brush("#6E835D"); copy.Children.Add(kicker);
  var title = UI.Text("Một góc xanh.\nCả ngày cảm hứng.", 37); title.FontFamily = new FontFamily("Georgia"); title.LineHeight = 46; title.Margin = new Thickness(0, 12, 0, 12); copy.Children.Add(title);
  var intro = UI.Text("Mang thiên nhiên đến gần hơn với góc làm việc.\nKhám phá cây để bàn, cây đặt sàn và những chiếc chậu xinh.", 14); intro.Foreground = Botanical.Brush("#6D7D64"); intro.LineHeight = 23; copy.Children.Add(intro);
  var calls = new WrapPanel { Margin = new Thickness(0, 14, 0, 0) };
  var browse = UI.Primary(UI.Button("Khám phá bộ sưu tập", () => { categoryBar.BringIntoView(); search.Focus(); })); browse.Margin = new Thickness(0, 0, 10, 0); calls.Children.Add(browse);
  var viewCart = UI.Quiet(UI.Button("Xem giỏ hàng  →", openCart)); viewCart.Margin = new Thickness(0); calls.Children.Add(viewCart); copy.Children.Add(calls); hero.Children.Add(copy);
  var imagePanel = new Grid(); var heroPhoto = Botanical.Picture("HERO", 308); heroPhoto.Stretch = Stretch.UniformToFill; imagePanel.Children.Add(heroPhoto);
  var imageCaption = new Border { Background = Botanical.Brush("#F8F9F2"), CornerRadius = new CornerRadius(9), Padding = new Thickness(14, 8, 14, 8), Margin = new Thickness(20), VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Left };
  imageCaption.Child = new TextBlock { Text = "Một khoảng thở cho không gian của bạn", FontSize = 12, Foreground = Botanical.Brush("#4E6545") }; imagePanel.Children.Add(imageCaption); Grid.SetColumn(imagePanel, 1); hero.Children.Add(imagePanel);
  var heroFrame = UI.Round(hero, 18); heroFrame.Margin = new Thickness(0, 0, 16, 20); page.Children.Add(heroFrame);

  var values = new System.Windows.Controls.Primitives.UniformGrid { Columns = 3, Margin = new Thickness(0, 0, 16, 32) };
  foreach (var item in new[] { ("\uE8B7", "Tìm cây cho không gian của bạn", "Để bàn, đặt sàn và chậu trang trí"), ("\uEB9F", "Ngắm cây qua ảnh chụp thật", "Xem rõ kiểu lá, dáng cây và chậu"), ("\uE7BF", "Chọn cây, thêm giỏ, lập đơn", "Giá và số lượng luôn rõ ràng") })
  {
   var value = new DockPanel { Margin = new Thickness(4, 6, 18, 6) }; var icon = UI.Icon(item.Item1, 21); icon.Foreground = Botanical.Brush("#7E9467"); icon.Margin = new Thickness(0, 0, 14, 0); DockPanel.SetDock(icon, Dock.Left); value.Children.Add(icon);
   var text = new StackPanel(); var label = UI.Text(item.Item2, 13, true); label.Margin = new Thickness(0, 0, 0, 5); text.Children.Add(label); var detail = UI.Text(item.Item3, 12); detail.Foreground = Botanical.Brush("#7C8874"); detail.Margin = new Thickness(0); text.Children.Add(detail); value.Children.Add(text); values.Children.Add(value);
  }
  page.Children.Add(values);
  var heading = new DockPanel { Margin = new Thickness(0, 0, 16, 14) };
  var manage = UI.Quiet(UI.Button("Quản lý sản phẩm  ↗", openProducts)); manage.FontSize = 12; manage.VerticalAlignment = VerticalAlignment.Center; DockPanel.SetDock(manage, Dock.Right); heading.Children.Add(manage);
  var section = new StackPanel(); var eyebrow = UI.Text("BỘ SƯU TẬP GREENOFFICE", 10, true); eyebrow.Foreground = Botanical.Brush("#849078"); section.Children.Add(eyebrow); var labelTitle = UI.Text("Chọn một người bạn xanh.", 28); labelTitle.FontFamily = new FontFamily("Georgia"); labelTitle.Margin = new Thickness(0, 2, 0, 4); section.Children.Add(labelTitle); heading.Children.Add(section); page.Children.Add(heading);
  categoryBar.Margin = new Thickness(0, 0, 0, 14); page.Children.Add(categoryBar);

  var tools = new DockPanel { Margin = new Thickness(0, 0, 16, 0) };
  var reload = UI.Button("", Reload); reload.Content = UI.Icon("\uE72C", 17); reload.Width = 44; reload.Margin = new Thickness(8, 0, 0, 0); reload.ToolTip = "Làm mới giá và tồn kho"; AutomationProperties.SetName(reload, "Làm mới danh sách sản phẩm"); DockPanel.SetDock(reload, Dock.Right); tools.Children.Add(reload);
  favoritesOnly.Checked += (_, _) => Render(); favoritesOnly.Unchecked += (_, _) => Render(); DockPanel.SetDock(favoritesOnly, Dock.Right); tools.Children.Add(favoritesOnly);
  sort.Margin = new Thickness(12, 0, 0, 0); sort.SelectionChanged += (_, _) => Render(); AutomationProperties.SetName(sort, "Sắp xếp sản phẩm"); DockPanel.SetDock(sort, Dock.Right); tools.Children.Add(sort);
  search.TextChanged += (_, _) => Render(); tools.Children.Add(UI.SearchField(search, "Bạn đang tìm cây gì? Tìm tên hoặc SKU…")); page.Children.Add(tools);
  count.Foreground = Botanical.Brush("#7B8873"); count.Margin = new Thickness(0, 18, 0, 16); page.Children.Add(count);
  page.Children.Add(cards);
  empty.Children.Add(UI.Text("Chưa tìm thấy người bạn xanh phù hợp", 21, true)); empty.Children.Add(UI.Text("Thử tên khác, đổi danh mục hoặc bỏ bộ lọc yêu thích.", 14)); empty.Children.Add(UI.Button("Xóa bộ lọc", () => { search.Text = ""; selectedCategory = null; favoritesOnly.IsChecked = false; sort.SelectedIndex = 0; Render(); })); page.Children.Add(empty);
  var foot = new DockPanel { Margin = new Thickness(0, 12, 16, 0) }; var signature = UI.Text("GreenOffice", 22); signature.FontFamily = new FontFamily("Georgia"); DockPanel.SetDock(signature, Dock.Left); foot.Children.Add(signature); var note = UI.Text("Ảnh tham khảo loại cây và chậu.\nGiá và tồn kho theo dữ liệu cửa hàng.", 12); note.Foreground = Botanical.Brush("#7D8975"); note.TextAlignment = TextAlignment.Right; foot.Children.Add(note); page.Children.Add(new Border { Child = foot, BorderBrush = Botanical.Brush("#E3E9DD"), BorderThickness = new Thickness(0, 1, 0, 0), Margin = new Thickness(0, 10, 0, 0) });

  scroll.Content = page; var root = new Grid(); root.Children.Add(scroll);
  var toastContent = new DockPanel(); var dismiss = UI.Quiet(UI.Button("×", () => toast.Visibility = Visibility.Collapsed)); dismiss.Width = 28; dismiss.MinHeight = 28; dismiss.Padding = new Thickness(0); dismiss.Margin = new Thickness(8, 0, 0, 0); dismiss.FontSize = 20; dismiss.ToolTip = "Đóng thông báo"; DockPanel.SetDock(dismiss, Dock.Right); toastContent.Children.Add(dismiss);
  var toastText = new StackPanel(); toastText.Children.Add(notice); var seeCart = UI.Quiet(UI.Button("Xem giỏ hàng  →", openCart)); seeCart.HorizontalAlignment = HorizontalAlignment.Left; seeCart.Padding = new Thickness(0, 6, 0, 4); seeCart.Margin = new Thickness(0); toastText.Children.Add(seeCart); toastContent.Children.Add(toastText);
  toast = UI.Card(toastContent, "#F3F7EE"); toast.Width = 380; toast.Margin = new Thickness(24); toast.HorizontalAlignment = HorizontalAlignment.Right; toast.VerticalAlignment = VerticalAlignment.Bottom; toast.Visibility = Visibility.Collapsed; toast.Effect = new DropShadowEffect { Color = Colors.Black, Opacity = 0.10, BlurRadius = 20, ShadowDepth = 3 }; root.Children.Add(toast);
  Content = root; cards.SizeChanged += (_, _) => FitCards(); Reload();
 }

 public void Reload()
 {
  products = CatalogProduct.Load(); categoryBar.Children.Clear(); categoryButtons.Clear();
  var categories = Db.Query("SELECT Id,Name FROM Categories ORDER BY Id");
  if (selectedCategory is not null && !categories.Rows.Cast<System.Data.DataRow>().Any(r => Convert.ToInt32(r["Id"]) == selectedCategory)) selectedCategory = null;
  void CategoryButton(string title, int? id, int total)
  {
   var b = UI.Button($"{title}  ·  {total}", () => { selectedCategory = id; Render(); }); b.Padding = new Thickness(16, 9, 16, 9); b.Margin = new Thickness(0, 4, 10, 4); categoryBar.Children.Add(b); categoryButtons.Add((b, id));
  }
  CategoryButton("Tất cả", null, products.Count);
  foreach (System.Data.DataRow row in categories.Rows) { int id = Convert.ToInt32(row["Id"]); CategoryButton(row["Name"].ToString()!, id, products.Count(p => p.CategoryId == id)); }
  Render();
 }
 private void Render()
 {
  IEnumerable<CatalogProduct> list = products;
  string query = search.Text.Trim(); if (query.Length > 0) list = list.Where(p => p.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) || p.SKU.Contains(query, StringComparison.OrdinalIgnoreCase));
  if (selectedCategory is not null) list = list.Where(p => p.CategoryId == selectedCategory);
  if (favoritesOnly.IsChecked == true) list = list.Where(p => favorites.Contains(p.SKU));
  list = sort.SelectedIndex switch { 1 => list.OrderBy(p => p.Price), 2 => list.OrderByDescending(p => p.Price), 3 => list.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase), _ => list };
  var result = list.ToList(); count.Text = $"Hiển thị {result.Count} / {products.Count} sản phẩm"; cards.Children.Clear(); empty.Visibility = result.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
  foreach (var c in categoryButtons) { bool active = c.Category == selectedCategory; c.Button.Background = Botanical.Brush(active ? "#234F3C" : "#FFFFFF"); c.Button.Foreground = active ? Brushes.White : Botanical.Brush("#6A7A60"); c.Button.BorderBrush = Botanical.Brush(active ? "#234F3C" : "#DFE6DA"); }
  foreach (var product in result) cards.Children.Add(ProductTile(product)); FitCards();
 }
 private void FitCards()
 {
  double available = cards.ActualWidth; if (available < 300) return;
  int columns = Math.Max(1, (int)Math.Floor(available / 246)); double width = Math.Floor(available / columns) - 16;
  foreach (Border card in cards.Children) if (Math.Abs(card.Width - width) > 0.5) card.Width = width;
 }
 private FrameworkElement ProductTile(CatalogProduct product)
 {
  var stack = new StackPanel(); var frame = new Grid { Height = 218, Background = Brushes.White };
  var photo = Botanical.Picture(product.SKU, 196); photo.Margin = new Thickness(15, 17, 15, 5);
  var open = UI.Quiet(UI.Button("", () => OpenDetail(product))); open.Content = photo; open.Padding = new Thickness(0); open.Margin = new Thickness(0); open.ToolTip = "Xem chi tiết " + product.Name; AutomationProperties.SetName(open, "Xem " + product.Name); frame.Children.Add(open);
  var favorite = UI.Button(favorites.Contains(product.SKU) ? "♥" : "♡", () => ToggleFavorite(product.SKU)); favorite.HorizontalAlignment = HorizontalAlignment.Right; favorite.VerticalAlignment = VerticalAlignment.Top; favorite.Width = 34; favorite.Height = 34; favorite.MinHeight = 34; favorite.FontSize = 22; favorite.Padding = new Thickness(0); favorite.Margin = new Thickness(10); favorite.Background = Botanical.Brush("#F6F8F2"); favorite.BorderThickness = new Thickness(0); favorite.Foreground = Botanical.Brush(favorites.Contains(product.SKU) ? "#8D583B" : "#68795C"); favorite.ToolTip = "Lưu hoặc bỏ yêu thích"; AutomationProperties.SetName(favorite, "Yêu thích " + product.Name); frame.Children.Add(favorite);
  var status = new TextBlock { Text = product.Stock == 0 ? "Tạm hết hàng" : product.Stock <= 5 ? $"Còn {product.Stock} sản phẩm" : "Còn hàng", FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = Botanical.Brush(product.Stock == 0 ? "#8B7164" : "#718352") };
  var stock = new Border { Child = status, Background = Botanical.Brush(product.Stock == 0 ? "#F4EFE8" : "#F0F5E9"), CornerRadius = new CornerRadius(5), Padding = new Thickness(9, 5, 9, 5), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12, 14, 50, 0), IsHitTestVisible = false }; frame.Children.Add(stock); stack.Children.Add(frame);
  var info = new StackPanel { Margin = new Thickness(18, 4, 18, 18) }; var category = UI.Text(product.Category.ToUpperInvariant(), 10, true); category.Foreground = Botanical.Brush("#8A947D"); category.Margin = new Thickness(0, 6, 0, 6); info.Children.Add(category);
  var name = UI.Quiet(UI.Button(product.Name, () => OpenDetail(product))); name.Padding = new Thickness(0); name.Margin = new Thickness(0, 0, 0, 6); name.HorizontalContentAlignment = HorizontalAlignment.Left; name.MinHeight = 48; name.Content = new TextBlock { Text = product.Name, FontSize = 17, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, MaxHeight = 48, LineHeight = 24, LineStackingStrategy = LineStackingStrategy.BlockLineHeight, TextTrimming = TextTrimming.CharacterEllipsis }; info.Children.Add(name);
  var price = UI.Text(product.PriceLabel, 20, true); price.Margin = new Thickness(0, 0, 0, 14); info.Children.Add(price);
  var add = UI.Button(product.Stock > 0 ? "Thêm vào giỏ" : "Tạm hết hàng", () => Add(product, 1)); if (product.Stock > 0) UI.WithIcon(add, "\uE7BF", "Thêm vào giỏ"); add.Margin = new Thickness(0); add.IsEnabled = product.Stock > 0; AutomationProperties.SetName(add, "Thêm " + product.Name + " vào giỏ hàng"); info.Children.Add(add); stack.Children.Add(info);
  var card = new Border { Width = 246, Margin = new Thickness(0, 0, 16, 22), Child = stack, Background = Brushes.White, BorderBrush = Botanical.Brush("#E3E9DE"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14) };
  card.MouseEnter += (_, _) => { card.BorderBrush = Botanical.Brush("#B7C9A7"); card.Effect = new DropShadowEffect { Color = Colors.Black, Opacity = 0.06, BlurRadius = 16, ShadowDepth = 3 }; };
  card.MouseLeave += (_, _) => { card.BorderBrush = Botanical.Brush("#E3E9DE"); card.Effect = null; }; return card;
 }
 private void Add(CatalogProduct product, int quantity)
 {
  cart.Add(product, quantity); notice.Text = $"Đã thêm {quantity} × {product.Name}.\nGiỏ hàng hiện có {cart.Count} sản phẩm."; toast.Visibility = Visibility.Visible;
 }
 private void ToggleFavorite(string sku)
 {
  if (!favorites.Add(sku)) favorites.Remove(sku);
  Directory.CreateDirectory(Path.GetDirectoryName(favoritesFile)!); File.WriteAllText(favoritesFile, JsonSerializer.Serialize(favorites)); Render();
 }
 private void OpenDetail(CatalogProduct product)
 {
  var window = new Window { Owner = Window.GetWindow(this), Title = product.Name + " | GreenOffice", Width = Math.Min(1000, SystemParameters.WorkArea.Width - 40), Height = Math.Min(735, SystemParameters.WorkArea.Height - 40), MinWidth = 820, MinHeight = 600, WindowStartupLocation = WindowStartupLocation.CenterOwner };
  var root = new DockPanel { Margin = new Thickness(28) };
  var breadcrumb = UI.Text("CỬA HÀNG   /   " + product.Category.ToUpperInvariant(), 11, true); breadcrumb.Foreground = Botanical.Brush("#849176"); breadcrumb.Margin = new Thickness(0, 0, 0, 22); DockPanel.SetDock(breadcrumb, Dock.Top); root.Children.Add(breadcrumb);
  var grid = new Grid(); grid.ColumnDefinitions.Add(new() { Width = new GridLength(1, GridUnitType.Star) }); grid.ColumnDefinitions.Add(new() { Width = new GridLength(1, GridUnitType.Star) });
  var photo = Botanical.Picture(product.SKU, 410); photo.Margin = new Thickness(22); var photoCard = UI.Card(photo); photoCard.Margin = new Thickness(0, 0, 30, 0); photoCard.Padding = new Thickness(0); photoCard.VerticalAlignment = VerticalAlignment.Top; grid.Children.Add(photoCard);
  var content = new StackPanel(); var title = UI.Text(product.Name, 30); title.FontFamily = new FontFamily("Georgia"); content.Children.Add(title);
  var sku = UI.Text($"SKU: {product.SKU}   ·   {product.Category}", 12); sku.Foreground = Botanical.Brush("#849176"); content.Children.Add(sku); content.Children.Add(UI.Text(product.PriceLabel, 27, true));
  var info = Botanical.Info(product.SKU); var description = UI.Text(info?.Description ?? "Sản phẩm cho không gian làm việc. Liên hệ cửa hàng để biết thêm thông tin về sản phẩm.", 14); description.Foreground = Botanical.Brush("#6E7C67"); description.LineHeight = 23; content.Children.Add(description);
  var stock = UI.Text(product.Stock > 0 ? $"●  Đang có sẵn · {product.Stock} sản phẩm" : "●  Sản phẩm tạm hết hàng", 13, true); stock.Foreground = Botanical.Brush(product.Stock > 0 ? "#67824E" : "#A36B48"); stock.Margin = new Thickness(0, 10, 0, 14); content.Children.Add(stock);
  content.Children.Add(UI.Text("Số lượng", 13, true)); var quantity = new TextBox { Text = "1", Width = 58, Margin = new Thickness(0), Padding = new Thickness(6, 10, 6, 10), TextAlignment = TextAlignment.Center }; AutomationProperties.SetName(quantity, "Số lượng thêm vào giỏ");
  void Step(int delta) { int n = Rules.Integer(quantity.Text, "Số lượng", 1); quantity.Text = Math.Clamp((long)n + delta, 1, Math.Max(1, product.Stock)).ToString(); }
  var stepper = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 14) }; var minus = UI.Button("−", () => Step(-1)); minus.Margin = new Thickness(0, 0, 6, 0); minus.Width = 40; minus.Padding = new Thickness(0); stepper.Children.Add(minus); stepper.Children.Add(quantity); var plus = UI.Button("+", () => Step(1)); plus.Margin = new Thickness(6, 0, 0, 0); plus.Width = 40; plus.Padding = new Thickness(0); stepper.Children.Add(plus); stepper.IsEnabled = product.Stock > 0; content.Children.Add(stepper);
  var add = UI.Button("Thêm vào giỏ hàng", () => { Add(product, Rules.Integer(quantity.Text, "Số lượng", 1)); window.Close(); }); UI.WithIcon(add, "\uE7BF", "Thêm vào giỏ hàng"); add.IsEnabled = product.Stock > 0; add.Margin = new Thickness(0, 0, 0, 8); add.Padding = new Thickness(18, 14, 18, 14); content.Children.Add(add); var cartLink = UI.Quiet(UI.Button("Xem giỏ hàng  →", () => { window.Close(); openCart(); })); cartLink.Margin = new Thickness(0, 0, 0, 12); content.Children.Add(cartLink);
  var care = new StackPanel(); care.Children.Add(UI.Text("Chăm sóc & lưu ý", 14, true)); var careText = UI.Text(info?.Care ?? "Chọn vị trí, ánh sáng và cách tưới phù hợp với từng sản phẩm.", 12); careText.Foreground = Botanical.Brush("#78866E"); care.Children.Add(careText); var careCard = UI.Card(care, "#EFF3E9"); careCard.Margin = new Thickness(0, 0, 0, 12); careCard.Padding = new Thickness(15, 8, 15, 10); content.Children.Add(careCard);
  var note = UI.Text("Ảnh chụp tham khảo loại cây và chậu. Hình dáng và kích thước hàng thực tế có thể khác.", 11); note.Foreground = Botanical.Brush("#8A947E"); content.Children.Add(note);
  var textScroll = new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 0, 10, 0) }; Grid.SetColumn(textScroll, 1); grid.Children.Add(textScroll); root.Children.Add(grid); window.Content = root; window.ShowDialog();
 }
}
