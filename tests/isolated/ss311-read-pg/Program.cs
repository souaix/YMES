using Npgsql;
using YMes.Api.SystemSettings;
using System.Security.Cryptography;
using System.Text.Json;
const string root=@"D:\YMes\.tools\pg14-local-qa-20261202\ss311-real-read-qa";
const string datadir="D:/YMes/.tools/pg14-local-qa-20261202/ss311-real-read-qa/data";
var src=Path.GetFullPath(Path.Combine(Environment.CurrentDirectory,"src","YMes.Api","SystemSettings","SerialMaxRead.cs"));
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(src))).ToLowerInvariant()!="a297afcf42d398af9d5135f6bec4d97a04754b9bf02452a95ea074ac90dd8688")throw new Exception("on-disk source changed");
var id=File.ReadAllText(Path.Combine(root,"cluster-id.txt")).Trim();if(!ulong.TryParse(id,out _)||id=="7483802566828922547")throw new Exception("wrong cluster id");
var cb=new NpgsqlConnectionStringBuilder{Host="127.0.0.1",Port=15556,Database="ss311_read_qa",Username="postgres",Pooling=false,Timeout=5,CommandTimeout=5};cb["Passfile"]=Path.Combine(root,"pgpass.txt");
await using var admin=new NpgsqlConnection(cb.ConnectionString);await admin.OpenAsync();
await using(var cmd=new NpgsqlCommand("SELECT (pg_control_system()).system_identifier::text,host(inet_server_addr()),inet_server_port(),current_database(),current_setting('data_directory')",admin))await using(var r=await cmd.ExecuteReaderAsync())if(!await r.ReadAsync()||r.GetString(0)!=id||r.GetString(1)!="127.0.0.1"||r.GetInt32(2)!=15556||r.GetString(3)!="ss311_read_qa"||r.GetString(4).Replace('\\','/')!=datadir)throw new Exception("target mismatch");
async Task Exec(string text){await using var cmd=new NpgsqlCommand(text,admin);await cmd.ExecuteNonQueryAsync();}
await Exec("""
CREATE ROLE ss311_reader NOLOGIN;CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblsysserialcreatemax(serialtype varchar(50) NOT NULL,serialstring varchar(50) NOT NULL,seriallength numeric(2,0) NOT NULL,decimaltype numeric(1,0) NOT NULL,maxserialno numeric(19,0),xx_bu varchar(50),PRIMARY KEY(serialtype,serialstring,seriallength,decimaltype));
GRANT USAGE ON SCHEMA "YMES" TO ss311_reader;GRANT SELECT ON "YMES".tblsysserialcreatemax TO ss311_reader;
INSERT INTO "YMES".tblsysserialcreatemax VALUES
('MONO','A',1,0,9999999999999999999,'BU'),('MONO','A',1,1,-9999999999999999999,NULL),('MONO','A',2,0,NULL,NULL),('MONO','literal%_\',1,0,0,'ZERO'),('MONO','晶圓',1,0,9007199254740993,NULL),('MONO','🙂',1,0,42,NULL),('LOTNO','NaN',1,0,'NaN',NULL);
""");
var reader=new NpgsqlConnectionStringBuilder(cb.ConnectionString){Options="-c role=ss311_reader"};await using var ds=NpgsqlDataSource.Create(reader.ConnectionString);var source=new PostgresSerialMaxReadSource(ds);var permission=new Allow();int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
async Task<SerialMaxReadResponse> Query(string type="MONO",string term="",int page=1,int size=10)=>await SerialMaxReadHandler.ListAsync("QA",type,term,page,size,permission,source);
var p1=await Query(page:1,size:2);var p2=await Query(page:2,size:2);var p3=await Query(page:3,size:2);Check(p1.Status==200&&p2.Status==200&&p3.Status==200,"three pages");var rows=p1.Rows!.Concat(p2.Rows!).Concat(p3.Rows!).ToArray();
Check(rows.Length==6&&rows.Select(x=>(x.SerialType,x.SerialString,x.SerialLength,x.DecimalType)).Distinct().Count()==6,"four key pagination");Check(rows[0].SerialString=="A"&&rows[0].DecimalType==0&&rows[1].DecimalType==1&&rows[2].SerialLength==2,"numeric C tie ordering");
Check(rows[0].MaxSerialNo=="9999999999999999999"&&rows[0].XxBu=="BU","19 digit max");Check(rows[1].MaxSerialNo=="-9999999999999999999"&&rows[1].XxBu is null,"19 digit min nullable BU");Check(rows[2].MaxSerialNo is null&&rows[3].MaxSerialNo=="0","null distinct zero");Check(rows[4].SerialString=="晶圓"&&rows[4].MaxSerialNo=="9007199254740993"&&rows[5].SerialString=="🙂","Unicode order and exact integer");Check(JsonSerializer.Serialize(rows[0]).Contains("\"MaxSerialNo\":\"9999999999999999999\""),"JSON string");
Check((await Query(term:"%_\\")).Rows!.Single().SerialString=="literal%_\\","wildcards literal");Check((await Query(term:"晶")).Rows!.Single().SerialString=="晶圓","Chinese exact substring");Check((await Query(term:"a")).Rows!.Single().SerialString=="literal%_\\","case sensitive");Check((await Query(term:"' OR 1=1--")).Rows!.Count==0,"SQL literal");var nan=await Query("LOTNO");Check(nan.Status==503&&nan.Rows is null,"NaN fails closed without partial rows");
await Exec("REVOKE SELECT ON \"YMES\".tblsysserialcreatemax FROM ss311_reader");var denied=await Query();Check(denied.Status==503&&denied.Rows is null,"revoked SELECT fails closed");Console.WriteLine($"PASS {checks} isolated PG/Npgsql source checks; no production authorization or HTTP");
sealed class Allow:ISerialMaxReadPermission{public Task<bool> CanReadAsync(string actor,CancellationToken ct)=>Task.FromResult(true);}
