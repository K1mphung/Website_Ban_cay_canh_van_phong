using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
namespace GreenOffice;

public sealed record PhotoAsset(string SKU,string File,string Url,string Source,string Description,string Care);
public static class Botanical
{
 private static readonly string Storage=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GreenOffice24880050");
 private static readonly ConcurrentDictionary<string,Lazy<Task<ImageSource?>>> Pending=new(StringComparer.OrdinalIgnoreCase);
 private static readonly ConcurrentDictionary<string,(DateTime Modified,long Length,ImageSource Image)> Decoded=new(StringComparer.OrdinalIgnoreCase);
 private static readonly HttpClient Http=new(){Timeout=TimeSpan.FromSeconds(18)};
 private static readonly Lazy<Dictionary<string,PhotoAsset>> Assets=new(()=>{
  try{return (JsonSerializer.Deserialize<List<PhotoAsset>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Assets","photo-sources.json")))??new()).ToDictionary(x=>x.SKU,StringComparer.OrdinalIgnoreCase);}
  catch(IOException){return new(StringComparer.OrdinalIgnoreCase);}catch(JsonException){return new(StringComparer.OrdinalIgnoreCase);}
 });
 public static event Action? PhotosChanged;
 public static SolidColorBrush Brush(string hex)=>(SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
 public static PhotoView Picture(string sku,double height=140)=>new(){Sku=sku,Height=height};
 public static PhotoAsset? Info(string sku)=>Assets.Value.GetValueOrDefault(sku);
 private static string CustomPath(string sku)=>Path.Combine(Storage,"ProductPhotos",Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sku)))+".png");
 private static string? LocalPath(string sku)
 {
  var custom=CustomPath(sku);if(File.Exists(custom))return custom;
  if(!Assets.Value.TryGetValue(sku,out var asset))return null;
  var bundled=Path.Combine(AppContext.BaseDirectory,"Assets","Photos",asset.File);if(File.Exists(bundled))return bundled;
  var cached=Path.Combine(Storage,"StockPhotos",asset.File);return File.Exists(cached)?cached:null;
 }
 private static ImageSource Decode(string path)
 {
  var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.DecodePixelWidth=1400;bitmap.UriSource=new Uri(Path.GetFullPath(path));bitmap.EndInit();bitmap.Freeze();return bitmap;
 }
 public static ImageSource? Source(string sku)
 {
  try
  {
   var path=LocalPath(sku);if(path is null)return null;
   var file=new FileInfo(path);
   if(Decoded.TryGetValue(path,out var cached)&&cached.Modified==file.LastWriteTimeUtc&&cached.Length==file.Length)return cached.Image;
   var image=Decode(path);Decoded[path]=(file.LastWriteTimeUtc,file.Length,image);return image;
  }
  catch(Exception ex) when(ex is IOException or NotSupportedException or FileFormatException or UnauthorizedAccessException){return null;}
 }
 public static Task<ImageSource?> GetAsync(string sku)
 {
  var local=Source(sku);if(local is not null)return Task.FromResult<ImageSource?>(local);
  return Pending.GetOrAdd(sku,key=>new Lazy<Task<ImageSource?>>(()=>DownloadAsync(key))).Value;
 }
 private static async Task<ImageSource?> DownloadAsync(string sku)
 {
  if(!Assets.Value.TryGetValue(sku,out var asset))return null;
  try
  {
   using var request=new HttpRequestMessage(HttpMethod.Get,asset.Url);request.Headers.UserAgent.ParseAdd("Mozilla/5.0 GreenOffice/1.0");request.Headers.Referrer=new Uri(asset.Source);
   using var response=await Http.SendAsync(request,HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);response.EnsureSuccessStatusCode();
   if(response.Content.Headers.ContentLength>15*1024*1024)return null;
   using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(18));using var stream=await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
   using var bytes=new MemoryStream();var buffer=new byte[16384];int count;
   while((count=await stream.ReadAsync(buffer.AsMemory(),timeout.Token).ConfigureAwait(false))>0){if(bytes.Length+count>15*1024*1024)return null;bytes.Write(buffer,0,count);}
   if(bytes.Length<100)return null;
   var directory=Path.Combine(Storage,"StockPhotos");Directory.CreateDirectory(directory);
   var destination=Path.Combine(directory,asset.File);var temporary=destination+"."+Guid.NewGuid().ToString("N")+".part";
   try{await File.WriteAllBytesAsync(temporary,bytes.ToArray(),timeout.Token).ConfigureAwait(false);var image=Decode(temporary);File.Move(temporary,destination,true);return image;}
   finally{if(File.Exists(temporary))File.Delete(temporary);}
  }
  catch(Exception ex) when(ex is HttpRequestException or IOException or OperationCanceledException or NotSupportedException or FileFormatException or UnauthorizedAccessException){return null;}
 }
 public static async Task WarmupAsync()=>await Task.WhenAll(Assets.Value.Keys.Select(GetAsync));
 public static void Retry(){Pending.Clear();Decoded.Clear();PhotosChanged?.Invoke();}
 public static void ChoosePhoto(string sku)
 {
  var pick=new OpenFileDialog{Title="Chọn ảnh thật cho sản phẩm",Filter="Ảnh sản phẩm|*.jpg;*.jpeg;*.png;*.bmp",CheckFileExists=true};if(pick.ShowDialog()!=true)return;
  if(new FileInfo(pick.FileName).Length>15*1024*1024)throw new Exception("Chọn ảnh nhỏ hơn 15 MB.");
  var image=Decode(pick.FileName);var target=CustomPath(sku);Directory.CreateDirectory(Path.GetDirectoryName(target)!);
  var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create((BitmapSource)image));
  var temporary=target+".tmp";try{using(var file=File.Create(temporary))encoder.Save(file);File.Move(temporary,target,true);}finally{if(File.Exists(temporary))File.Delete(temporary);}
  Pending.TryRemove(sku,out _);Decoded.TryRemove(target,out _);PhotosChanged?.Invoke();
 }
}

public sealed class PhotoView:Grid
{
 public static readonly DependencyProperty SkuProperty=DependencyProperty.Register(nameof(Sku),typeof(string),typeof(PhotoView),new PropertyMetadata("",(d,e)=>((PhotoView)d).Reload()));
 public string Sku{get=>(string)GetValue(SkuProperty);set=>SetValue(SkuProperty,value);}
 private readonly Image photo=new(){Stretch=System.Windows.Media.Stretch.Uniform};
 private readonly TextBlock placeholder=new(){Text="Đang tải ảnh…",FontSize=13,Foreground=Botanical.Brush("#7C8976"),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(15)};
 private int version;
 public PhotoView()
 {
  ClipToBounds=true;Background=Brushes.White;Children.Add(photo);Children.Add(placeholder);
  Loaded+=(_,_)=>{Botanical.PhotosChanged+=Reload;Reload();};Unloaded+=(_,_)=>{Botanical.PhotosChanged-=Reload;version++;};
 }
 public Stretch Stretch{get=>photo.Stretch;set=>photo.Stretch=value;}
 private async void Reload()
 {
  int current=++version;var sku=Sku;photo.Source=null;placeholder.Text="Đang tải ảnh…";placeholder.Visibility=Visibility.Visible;
  System.Windows.Automation.AutomationProperties.SetName(this,Botanical.Info(sku)?.Description??"Ảnh sản phẩm "+sku);
  try{var image=await Botanical.GetAsync(sku);if(current!=version)return;photo.Source=image;placeholder.Visibility=image is null?Visibility.Visible:Visibility.Collapsed;placeholder.Text="Chưa có ảnh";}
  catch(Exception ex) when(ex is IOException or InvalidOperationException or NotSupportedException){if(current==version)placeholder.Text="Chưa có ảnh";}
 }
}
public sealed class PlantImageConverter:IValueConverter
{
 public object Convert(object value,Type targetType,object parameter,CultureInfo culture)=>Botanical.Source(value?.ToString()??"")??(object)DependencyProperty.UnsetValue;
 public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)=>Binding.DoNothing;
}
