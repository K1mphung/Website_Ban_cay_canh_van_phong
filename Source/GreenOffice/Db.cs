using System.IO;
using System.Data;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
namespace GreenOffice;
public static class Db
{
 public static SqlConnection Open()
 {
  var file = Path.Combine(AppContext.BaseDirectory, "database.config");
  var cs = XDocument.Load(file).Root?.Attribute("connectionString")?.Value;
  if (string.IsNullOrWhiteSpace(cs)) throw new InvalidOperationException("Thiếu chuỗi kết nối trong database.config.");
  var c = new SqlConnection(cs); c.Open(); return c;
 }
 public static SqlParameter P(string name, object? value) => new(name, value ?? DBNull.Value);
 public static SqlParameter Money(string name, decimal value) => new(name, SqlDbType.Decimal) { Precision=18, Scale=2, Value=value };
 public static SqlCommand Command(SqlConnection c, string sql, SqlTransaction? tx = null, params SqlParameter[] ps)
 {
  var cmd = new SqlCommand(sql,c,tx); cmd.Parameters.AddRange(ps); return cmd;
 }
 public static DataTable Query(string sql, params SqlParameter[] ps)
 {
  using var c = Open(); using var cmd = Command(c,sql,null,ps);
  using var adapter = new SqlDataAdapter(cmd); var dt = new DataTable(); adapter.Fill(dt); return dt;
 }
 public static int Execute(string sql, params SqlParameter[] ps)
 {
  using var c = Open(); using var cmd = Command(c,sql,null,ps); return cmd.ExecuteNonQuery();
 }
 public static string Pattern(string q) => "%"+q.Replace("[","[[]").Replace("%","[%]").Replace("_","[_]")+"%";
}
