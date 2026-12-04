using System.Globalization;
using Npgsql;
namespace MES.Api.Data;
public sealed partial class PostgresMasterDataRepository
{
 private readonly NpgsqlDataSource _dataSource=new();
 private static void AddVarchar(NpgsqlCommand c,string n,string? v)=>c.Values[n]=v;
 private static void AddNumeric(NpgsqlCommand c,string n,object? v)=>c.Values[n]=v;
 private static int ToInt32(object v)=>Convert.ToInt32(v,CultureInfo.InvariantCulture);
 private static string Required(string? v,string field,int max){var s=v?.Trim()??"";if(s.Length==0||s.Length>max)throw new ArgumentException(field);return s;}
 private static string RequiredCode(string? v,string field,int max)=>Required(v,field,max).ToUpperInvariant();
 private static string Optional(string? v,int max,string field="欄位")=>v?.Trim()??"";
 private static string NormalizeCode(string? v)=>(v??"").Trim().ToUpperInvariant();
 private static void ValidateActor(string actor){if(string.IsNullOrWhiteSpace(actor))throw new ArgumentException();}
 private static Exception BadRequest(string s)=>new ArgumentException(s);
 private static Exception Conflict(string s)=>new InvalidOperationException(s);
 private static Exception NotFound(string e,string n)=>new InvalidOperationException(e+n);
 private static bool Same(string? a,string? b)=>string.Equals(a,b,StringComparison.OrdinalIgnoreCase);
 private static void EnsureEditable(int state,int stamp,int expected){}
 private static void EnsureRemoval(int state,int requested,int stamp,int expected){}
 private static void ExecuteOptimisticUpdate(NpgsqlCommand c,string message)=>c.ExecuteNonQuery();
}
