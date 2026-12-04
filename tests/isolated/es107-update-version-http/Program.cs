using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Options;
using YMes.Api.Ems;

var builder=WebApplication.CreateBuilder(new WebApplicationOptions{Args=[],EnvironmentName="Production"});
builder.Logging.ClearProviders(); builder.WebHost.ConfigureKestrel(o=>o.Listen(IPAddress.Loopback,0));
var spy=new EquipmentCapabilityBasisRepository(); builder.Services.AddSingleton(spy);
builder.Services.AddAuthentication("QA").AddScheme<AuthenticationSchemeOptions,QaAuth>("QA",_=>{});
builder.Services.AddAuthorization();builder.Services.AddControllers().AddApplicationPart(typeof(EquipmentCapabilityBasisController).Assembly);
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
try {
 var uri=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
 if(!IPAddress.TryParse(uri.Host,out var ip)||!IPAddress.IsLoopback(ip))throw new Exception("loopback required");
 using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=uri,Timeout=TimeSpan.FromSeconds(10)};
 int passed=0,failed=0;
 void Check(bool ok,string label){if(ok){passed++;Console.WriteLine("PASS "+label);}else{failed++;Console.Error.WriteLine("FAIL "+label);}}
 async Task<HttpStatusCode> Send(HttpMethod method,string path,string? json,string? auth="valid"){
   using var request=new HttpRequestMessage(method,path);if(auth!=null)request.Headers.Add("X-QA-Actor",auth);if(json!=null)request.Content=new StringContent(json,Encoding.UTF8,"application/json");
   using var response=await client.SendAsync(request);return response.StatusCode;
 }
 const string endpoint="/api/ems/equipment-capability-bases";
 const string put=endpoint+"/item?capItem=QA-CAP";
 foreach(var json in new[]{"{\"description\":\"QA\"}","{\"dataStamp\":null}","{\"dataStamp\":\"\"}","{\"dataStamp\":\"x\"}","{\"dataStamp\":9223372036854775808}","{\"dataStamp\":0,\"dataStamp\":1}","{\"dataStamp\":0,\"DataStamp\":1}","{\"dataStamp\":0,\"\\u0064ataStamp\":1}","{\"dataStampCount\":1}","{\"dataStamp\":0,\"dataStamp\":1,\"dataStampCount\":1}"}){
   var before=spy.Calls;var status=await Send(HttpMethod.Put,put,json);
   Check(status==HttpStatusCode.BadRequest&&spy.Calls==before,$"invalid {json}: 400 no call (got {(int)status}, delta {spy.Calls-before})");
 }
 foreach(var (json,stamp) in new[]{("{\"description\":\"QA\",\"dataStamp\":0}",0L),("{\"dataStamp\":1}",1L),("{\"dataStamp\":-1}",-1L),("{\"DataStamp\":\"1\"}",1L)}){
  var before=spy.Calls;var status=await Send(HttpMethod.Put,put,json);
  Check(status==HttpStatusCode.OK&&spy.Calls==before+1&&spy.Stamp==stamp&&spy.Actor=="QA-USER"&&spy.Description==(json.Contains("description",StringComparison.Ordinal)?"QA":null),$"valid {json} and description forwarded");
 }
 var calls=spy.Calls;Check(await Send(HttpMethod.Put,put,"{\"dataStamp\":0}",null)==HttpStatusCode.Unauthorized&&spy.Calls==calls,"anonymous PUT denied");
 calls=spy.Calls;Check(await Send(HttpMethod.Get,endpoint,null)==HttpStatusCode.OK&&spy.Calls==calls+1,"GET unchanged");
 calls=spy.Calls;Check(await Send(HttpMethod.Post,endpoint,"{\"capItem\":\"QA-CAP\",\"description\":\"QA\"}")==HttpStatusCode.OK&&spy.Calls==calls+1,"POST create without stamp unchanged");
 calls=spy.Calls;Check(await Send(HttpMethod.Post,endpoint+"/batch-delete","{\"items\":[{\"capItem\":\"QA-CAP\",\"issueState\":0,\"dataStamp\":0}]}")==HttpStatusCode.OK&&spy.Calls==calls+1,"POST batch-delete unchanged");
 calls=spy.Calls;Check(await Send(HttpMethod.Post,endpoint+"/approve?capItem=QA-CAP&dataStamp=0",null)==HttpStatusCode.Conflict&&spy.Calls==calls,"approve remains unavailable");
 var original=new EquipmentCapabilityBasisUpdateRequest("D",0);var (description,value)=original;
 Check(description=="D"&&value==0&&original.DataStamp==0,"existing DTO constructor and deconstruction");
 var changed=original with { DataStamp=1 };
 Check(changed==new EquipmentCapabilityBasisUpdateRequest("D",1)&&original==new EquipmentCapabilityBasisUpdateRequest("D",0),"existing DTO record equality and with");
 Check(original.ToString()=="EquipmentCapabilityBasisUpdateRequest { Description = D, DataStamp = 0 }","existing DTO record string");
 var jsonOut=System.Text.Json.JsonSerializer.Serialize(new EquipmentCapabilityBasisUpdateBody { Description="D", DataStamp=0 },new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
 Check(jsonOut.Contains("\"dataStamp\":0",StringComparison.Ordinal)&&!jsonOut.Contains("dataStampCount",StringComparison.OrdinalIgnoreCase),"internal presence counter not serialized");
 Console.WriteLine($"{passed} passed, {failed} failed; real MVC + synthetic auth + memory spy; no DB");if(failed!=0)Environment.ExitCode=1;
} finally{await app.StopAsync();await app.DisposeAsync();}
sealed class QaAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){
 protected override Task<AuthenticateResult> HandleAuthenticateAsync()=>Task.FromResult(Request.Headers["X-QA-Actor"]=="valid"?AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"QA-USER")],Scheme.Name)),Scheme.Name)):AuthenticateResult.NoResult());
}
