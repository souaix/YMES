using Npgsql;
using Ss502FilterAst;
using System.Security.Cryptography;

// Fixed, disposable loopback cluster only. The on-disk source hash is not proof of DLL source provenance.
const string qaDir = @"D:\YMes\.tools\pg14-local-qa-20261202\ss502-ast-qa";
const string qaData = "D:/YMes/.tools/pg14-local-qa-20261202/ss502-ast-qa/data";
const string candidate = @"D:\YMes\.tools\rt310-20261130\tests\isolated\ss502-filter-ast\Candidate.cs";
const string candidateHash = "0cb617a1ff6613e22be360ea87c86572a4be91d5d359be9a1f522115e172ab7d";
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(candidate))).ToLowerInvariant() != candidateHash) throw new Exception("candidate hash changed");
var expectedId=File.ReadAllText(Path.Combine(qaDir,"cluster-id.txt")).Trim();
if (!ulong.TryParse(expectedId,out _) || expectedId=="7483802566828922547") throw new Exception("invalid local cluster id");
var builder=new NpgsqlConnectionStringBuilder { Host="127.0.0.1",Port=15544,Username="postgres",Database="ss502_ast_qa",Pooling=false,Timeout=5,CommandTimeout=5 };
builder["Passfile"]=Path.Combine(qaDir,"pgpass.txt");
await using var conn=new NpgsqlConnection(builder.ConnectionString);
await conn.OpenAsync();
await using(var identity=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",conn))
await using(var r=await identity.ExecuteReaderAsync()){
 if(!await r.ReadAsync() || r.GetString(0)!=expectedId || r.GetString(1)!="127.0.0.1" || r.GetInt32(2)!=15544 || r.GetString(3)!="ss502_ast_qa" || r.GetString(4).Replace('\\','/')!=qaData) throw new Exception("local cluster identity mismatch");
}
async Task Exec(string sql){await using var c=new NpgsqlCommand(sql,conn);await c.ExecuteNonQueryAsync();}
await Exec("CREATE SCHEMA \"QA\"; CREATE TABLE \"QA\".\"mock_a\" (\"id\" text PRIMARY KEY, \"state\" integer); CREATE TABLE \"QA\".\"mock_b\" (\"id\" text PRIMARY KEY, \"state\" integer);");
await using(var insert=new NpgsqlCommand("INSERT INTO \"QA\".\"mock_a\" VALUES (@id,@state)",conn)){
 var id=insert.Parameters.Add("id",NpgsqlTypes.NpgsqlDbType.Text);var state=insert.Parameters.Add("state",NpgsqlTypes.NpgsqlDbType.Integer);
 foreach(var (s,n) in new (string,int?)[]{("%_\\prefix",0),("O'Hare",2),("A🙂",-1),("ordinary",1),("none",null),("",0)}){id.Value=s;state.Value=n is null?DBNull.Value:n.Value;await insert.ExecuteNonQueryAsync();}
}
await Exec("INSERT INTO \"QA\".\"mock_b\" VALUES ('other',1)");
var acl=new Allow(); var checks=0;
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
async Task<List<string>> Get(string fn,Node expression){var result=await Handler.Build("qa",fn,expression,acl);if(result.Status!=200 || result.Command is null)throw new Exception("build rejected");await using var cmd=result.Command;cmd.Connection=conn;await using var r=await cmd.ExecuteReaderAsync();var resultIds=new List<string>();while(await r.ReadAsync())resultIds.Add(r.GetString(0));return resultIds;}
void Same(IEnumerable<string> a,params string[] expected)=>Check(a.ToHashSet().SetEquals(expected),"unexpected fixture IDs");
Same(await Get("QA_A",new Compare("id","eq","O'Hare")),"O'Hare");
Same(await Get("QA_A",new Compare("id","contains","%_\\")),"%_\\prefix");
Same(await Get("QA_A",new Compare("id","contains","🙂")),"A🙂");
Same(await Get("QA_A",new Compare("id","eq","' OR 1=1 --")));
Same(await Get("QA_A",new Compare("state","eq","-1")),"A🙂");
Same(await Get("QA_A",new Group(true,new Node[]{new Compare("state","eq","2"),new Compare("id","eq","ordinary")})),"O'Hare","ordinary");
Same(await Get("QA_A",new Group(false,new Node[]{new Compare("id","contains",""),new Compare("state","eq","0")})),"%_\\prefix","");
Same(await Get("QA_B",new Compare("id","contains","")),"other");
var all=await Get("QA_A",new Compare("id","contains",""));Check(all.Count==6 && all.Contains("none"),"empty contains includes all non-null ids");
Check((await Handler.Build("qa","QA_A",new Compare("state","eq","3"),acl)).Status==400,"state beyond max denied");
Check((await Handler.Build("qa","QA_A",new Compare("state","eq","-2"),acl)).Status==400,"state below min denied");
Check((await Handler.Build("qa","QA_A",new Compare("id","eq","\ud800"),acl)).Status==400,"surrogate denied");
await Exec("INSERT INTO \"QA\".\"mock_a\" SELECT 'bulk-' || n::text,0 FROM generate_series(1,105) AS n");
var bounded=await Get("QA_A",new Compare("id","contains","bulk-"));Check(bounded.Count==101,"SQL limit 101");
Console.WriteLine($"{checks} isolated PostgreSQL/Npgsql checks passed; no production DB or business data");
sealed class Allow:IAcl{public Task<bool> AllowAsync(string a,string f,CancellationToken ct)=>Task.FromResult(true);}
