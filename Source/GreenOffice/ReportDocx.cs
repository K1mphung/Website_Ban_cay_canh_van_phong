using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using System.Windows.Media.Imaging;
namespace GreenOffice;

public static class ReportDocx
{
 private static readonly XNamespace W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
 private static readonly XNamespace R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
 private static readonly XNamespace WP = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing";
 private static readonly XNamespace A = "http://schemas.openxmlformats.org/drawingml/2006/main";
 private static readonly XNamespace Pic = "http://schemas.openxmlformats.org/drawingml/2006/picture";
 private static readonly XNamespace Rel = "http://schemas.openxmlformats.org/package/2006/relationships";
 private static readonly XNamespace Ct = "http://schemas.openxmlformats.org/package/2006/content-types";
 private static XDocument Read(ZipArchive zip, string name) { using var s = zip.GetEntry(name)?.Open() ?? throw new IOException("Thiếu thành phần Word: " + name); return XDocument.Load(s); }
 private static void Write(ZipArchive zip, string name, XDocument document) { zip.GetEntry(name)?.Delete(); using var s = zip.CreateEntry(name).Open(); document.Save(s); }
 private static XElement Paragraph(XDocument document, string key)
 {
  var bookmark = document.Descendants(W + "bookmarkStart").SingleOrDefault(b => (string?)b.Attribute(W + "name") == key);
  return bookmark?.Ancestors(W + "p").FirstOrDefault() ?? throw new IOException("Mẫu báo cáo thiếu vị trí: " + key);
 }
 private static void ReplaceParagraph(XElement paragraph, XElement content)
 {
  foreach (var child in paragraph.Elements().Where(e => e.Name != W + "pPr").ToList()) child.Remove();
  paragraph.Element(W + "pPr")?.Element(W + "pBdr")?.Remove(); paragraph.Add(content);
 }
 public static void Create(string target, IReadOnlyDictionary<string, string> photos, string status)
 {
  string template = Path.Combine(AppContext.BaseDirectory, "Assets", "ReportTemplate.docx");
  if (!File.Exists(template)) throw new IOException("Thiếu Assets/ReportTemplate.docx. Sao chép đầy đủ thư mục Assets.");
  string temp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
  try
  {
   File.Copy(template, temp);
   using (var zip = ZipFile.Open(temp, ZipArchiveMode.Update))
   {
    var document = Read(zip, "word/document.xml"); var rels = Read(zip, "word/_rels/document.xml.rels"); var types = Read(zip, "[Content_Types].xml");
    if (!types.Root!.Elements(Ct + "Default").Any(x => (string?)x.Attribute("Extension") == "png")) types.Root.Add(new XElement(Ct + "Default", new XAttribute("Extension", "png"), new XAttribute("ContentType", "image/png")));
    int index = 0;
    foreach (var pair in photos)
    {
     index++; var paragraph = Paragraph(document, pair.Key); string id = "rIdEvidence" + index, filename = "evidence-" + index + ".png";
     var spacing = paragraph.Element(W + "pPr")?.Element(W + "spacing");
     spacing?.SetAttributeValue(W + "before", 0); spacing?.SetAttributeValue(W + "after", 0);
     int pixelWidth, pixelHeight;
     using (var s = File.OpenRead(pair.Value)) { var b = BitmapDecoder.Create(s, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None); pixelWidth = b.Frames[0].PixelWidth; pixelHeight = b.Frames[0].PixelHeight; }
     double scale = Math.Min(6.5 / pixelWidth, 2.35 / pixelHeight); long cx = (long)(pixelWidth * scale * 914400), cy = (long)(pixelHeight * scale * 914400);
     var image = zip.CreateEntry("word/media/" + filename, CompressionLevel.Optimal); using (var output = image.Open()) using (var input = File.OpenRead(pair.Value)) input.CopyTo(output);
     rels.Root!.Add(new XElement(Rel + "Relationship", new XAttribute("Id", id), new XAttribute("Type", R.NamespaceName + "/image"), new XAttribute("Target", "media/" + filename)));
     var picture = new XElement(Pic + "pic",
      new XElement(Pic + "nvPicPr", new XElement(Pic + "cNvPr", new XAttribute("id", index), new XAttribute("name", filename)), new XElement(Pic + "cNvPicPr")),
      new XElement(Pic + "blipFill", new XElement(A + "blip", new XAttribute(R + "embed", id)), new XElement(A + "stretch", new XElement(A + "fillRect"))),
      new XElement(Pic + "spPr", new XElement(A + "xfrm", new XElement(A + "off", new XAttribute("x", 0), new XAttribute("y", 0)), new XElement(A + "ext", new XAttribute("cx", cx), new XAttribute("cy", cy))), new XElement(A + "prstGeom", new XAttribute("prst", "rect"), new XElement(A + "avLst"))));
     var graphic = new XElement(A + "graphic", new XElement(A + "graphicData", new XAttribute("uri", Pic.NamespaceName), picture));
     var inline = new XElement(WP + "inline",
      new XAttribute("distT", 0), new XAttribute("distB", 0), new XAttribute("distL", 0), new XAttribute("distR", 0),
      new XElement(WP + "extent", new XAttribute("cx", cx), new XAttribute("cy", cy)),
      new XElement(WP + "docPr", new XAttribute("id", index), new XAttribute("name", pair.Key), new XAttribute("descr", "Ảnh giao diện WPF đang chạy, dữ liệu từ SQL Server")),
      new XElement(WP + "cNvGraphicFramePr", new XElement(A + "graphicFrameLocks", new XAttribute("noChangeAspect", 1))), graphic);
     var drawing = new XElement(W + "r", new XElement(W + "drawing", inline));
     ReplaceParagraph(paragraph, drawing);
    }
    if (document.Descendants(W + "bookmarkStart").Any(b => ((string?)b.Attribute(W + "name"))?.StartsWith("SHOT_") == true)) throw new IOException("Báo cáo chưa có đủ ảnh của tất cả các phần.");
    ReplaceParagraph(Paragraph(document, "REPORT_STATUS"), new XElement(W + "r", new XElement(W + "t", status)));
    Write(zip, "word/document.xml", document); Write(zip, "word/_rels/document.xml.rels", rels); Write(zip, "[Content_Types].xml", types);
   }
   File.Move(temp, target, true);
  }
  finally { if (File.Exists(temp)) File.Delete(temp); }
 }
}
