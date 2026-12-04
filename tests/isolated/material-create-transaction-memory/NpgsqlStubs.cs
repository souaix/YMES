namespace Npgsql;
public static class FakeDb
{
 public static readonly List<string> Events=[];public static string Fault="";public static string SelectSql="";public static object? SelectKey;public static bool Committed;public static bool AfterCommitRead;
 public static void Reset(string fault=""){Events.Clear();Fault=fault;SelectSql="";SelectKey=null;Committed=false;AfterCommitRead=false;}
 public static void Step(string name){Events.Add(name);if(Fault==name)throw new InvalidOperationException(name);}
}
public sealed class NpgsqlDataSource
{
 public NpgsqlCommand CreateCommand(string sql)=>new(sql,null,null);
 public NpgsqlConnection OpenConnection()=>new();
}
public sealed class NpgsqlConnection:IDisposable
{
 public NpgsqlTransaction BeginTransaction(){FakeDb.Events.Add("begin");return new();}
 public void Dispose(){}
}
public sealed class NpgsqlTransaction:IDisposable
{
 public void Commit(){FakeDb.Events.Add("commit");FakeDb.Committed=true;if(FakeDb.Fault=="commit-unknown")throw new InvalidOperationException("simulated lost commit response");}
 public void Dispose(){FakeDb.Events.Add(FakeDb.Committed?"dispose":"rollback");}
}
public sealed class NpgsqlCommand:IDisposable
{
 readonly string sql;readonly NpgsqlTransaction? transaction;public Dictionary<string,object?> Values=new();
 public NpgsqlCommand(string sql,NpgsqlConnection? c,NpgsqlTransaction? t){this.sql=sql;transaction=t;}
 public object ExecuteScalar(){FakeDb.Step("precheck");return false;}
 public int ExecuteNonQuery(){var kind=sql.Contains("INSERT INTO \"YMES\".tblmtlmaterialbasis")?"insert":sql.Contains("INSERT INTO \"YMES\".tblmtlmaterialproperty")?"properties":sql.Contains("INSERT INTO \"YMES\".tblmtlqcitem")?"qc":"other";FakeDb.Step(kind);return 1;}
 public NpgsqlDataReader ExecuteReader(){if(FakeDb.Committed)FakeDb.AfterCommitRead=true;FakeDb.SelectSql=sql;FakeDb.SelectKey=Values.GetValueOrDefault("no");if(transaction is null)throw new InvalidOperationException("read must use transaction");FakeDb.Step("select");return new();}
 public void Dispose(){}
}
public sealed class NpgsqlDataReader:IDisposable
{
 int index;public bool Read(){index++;return FakeDb.Fault=="missing"?false:index==1 || (FakeDb.Fault=="duplicate"&&index==2);}
 public string GetString(int i){if(FakeDb.Fault=="map")throw new InvalidOperationException("mapping failure");return i switch{0=>"QA-A",1=>"TYPE",2=>"Material",8=>"QTY",9=>"EA",_=>""};}
 public object GetValue(int i)=>i switch{5=>0,6=>0,7=>0,17=>0,18=>1,_=>0};
 public decimal GetDecimal(int i)=>0m;public bool GetBoolean(int i)=>false;public bool IsDBNull(int i)=>i==13;public DateTime GetDateTime(int i)=>new(2026,12,4);
 public void Dispose(){}
}
public sealed class PostgresException:Exception{public string SqlState=>"23505";}
public static class PostgresErrorCodes{public const string UniqueViolation="23505";}
