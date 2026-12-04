using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using YMes.Api.Quality;

var builder = WebApplication.CreateBuilder();
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");
builder.Services.AddSingleton<Npgsql.NpgsqlDataSource>();
builder.Services.AddAuthentication("synthetic").AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, SyntheticAuth>("synthetic", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
await app.StartAsync();
var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
using var client = new HttpClient { BaseAddress = new Uri(address) };
var values = new[] { "Normal-001", "MiXeD", " left ", "A+B", "A?B", "A#B", "A%B", "中-文", "A/B", "A%2FB", ".", "..", "a\\b" };
var methods = new[] { "details", "update", "delete", "approve", "disapprove" };
var failures = 0;
var checks = 0;
foreach (var value in values)
foreach (var method in methods)
foreach (var byKey in new[] { true, false })
{
    Qc303Repository.Received = null;
    // Equivalent to encodeURIComponent for these characters, including percent-encoding '/'.
    var segment = Uri.EscapeDataString(value);
    var suffix = method == "details" ? "/details" : method == "approve" ? "/approve" : method == "disapprove" ? "/disapprove" : "";
    var path = byKey ? "/api/qc/spec-bases-by-key" + suffix + "?serial=" + segment : "/api/qc/spec-bases/" + segment + suffix;
    using var request = new HttpRequestMessage(method == "details" ? HttpMethod.Get : method == "update" ? HttpMethod.Put : method == "delete" ? HttpMethod.Delete : HttpMethod.Post, path);
    if (method != "details") request.Content = JsonContent.Create(new { qcItemNo = "QA", issueState = 0, dataStamp = 0 });
    using var response = await client.SendAsync(request);
    var blockedLegacy = !byKey && (value.Contains('%') || value.Contains('/') || value.Contains('\\') || value is "." or "..");
    var ok = blockedLegacy ? (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed) && Qc303Repository.Received is null
        : response.StatusCode == HttpStatusCode.OK && Qc303Repository.Received == value;
    checks++;
    if (ok)
        Console.WriteLine($"PASS {(byKey ? "key" : "legacy")} {method} {System.Text.Json.JsonSerializer.Serialize(value)}");
    else
    {
        failures++;
        Console.WriteLine($"FAIL {(byKey ? "key" : "legacy")} {method} wanted={System.Text.Json.JsonSerializer.Serialize(value)} got={System.Text.Json.JsonSerializer.Serialize(Qc303Repository.Received)} HTTP={(int)response.StatusCode}");
    }
}
foreach (var method in methods)
{
    Qc303Repository.Received = null;
    var suffix = method == "details" ? "/details" : method == "approve" ? "/approve" : method == "disapprove" ? "/disapprove" : "";
    using var request = new HttpRequestMessage(method == "details" ? HttpMethod.Get : method == "update" ? HttpMethod.Put : method == "delete" ? HttpMethod.Delete : HttpMethod.Post, "/api/qc/spec-bases-by-key" + suffix + "?serial=A&serial=B");
    if (method != "details") request.Content = JsonContent.Create(new { qcItemNo = "QA", issueState = 0, dataStamp = 0 });
    using var response = await client.SendAsync(request);
    checks++;
    if (response.StatusCode != HttpStatusCode.BadRequest || Qc303Repository.Received is not null) { failures++; Console.WriteLine("FAIL duplicate query " + method); }
    else Console.WriteLine("PASS duplicate query " + method);
}
// Test MVC JSON model binding as well as the controller's guard. A zero is a
// valid explicit version; omitted and JSON null are not versions.
foreach (var method in new[] { "update", "delete", "approve", "disapprove" })
foreach (var byKey in new[] { true, false })
{
    var suffix = method == "approve" ? "/approve" : method == "disapprove" ? "/disapprove" : "";
    var path = byKey ? "/api/qc/spec-bases-by-key" + suffix + "?serial=QA" : "/api/qc/spec-bases/QA" + suffix;
    var cases = new List<(string Body, bool Valid)> {
        ("{}", false), ("{\"issueState\":0}", false), ("{\"issueState\":0,\"dataStamp\":null}", false),
        ("{\"issueState\":0,\"dataStamp\":0}", true),
        ("{\"issueState\":0,\"dataStamp\":1}", true),
        ("{\"issueState\":0,\"dataStamp\":-1}", true),
        ("{\"issueState\":0,\"dataStamp\":\"1\"}", true),
        ("{\"issueState\":0,\"dataStamp\":\"invalid\"}", false)
    };
    if (method != "approve") cases.AddRange([("{\"dataStamp\":0}", false), ("{\"issueState\":null,\"dataStamp\":0}", false)]);
    else cases.Add(("{\"dataStamp\":0}", true));
    foreach (var (body, valid) in cases)
    {
        Qc303Repository.Received = null;
        using var request = new HttpRequestMessage(method == "update" ? HttpMethod.Put : method == "delete" ? HttpMethod.Delete : HttpMethod.Post, path);
        request.Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
        using var response = await client.SendAsync(request);
        bool ok = valid ? response.StatusCode == HttpStatusCode.OK && Qc303Repository.Received == "QA" : response.StatusCode == HttpStatusCode.BadRequest && Qc303Repository.Received is null;
        checks++;
        if (!ok) { failures++; Console.WriteLine($"FAIL version {method} key={byKey} body={body} status={(int)response.StatusCode} received={Qc303Repository.Received}"); }
        else Console.WriteLine($"PASS version {method} key={byKey} body={body}");
    }
}
Qc303Repository.Received = null;
using (var create = await client.PostAsJsonAsync("/api/qc/spec-bases", new { qcItemNo = "QA" }))
{
    checks++;
    if (create.StatusCode != HttpStatusCode.OK || Qc303Repository.Received != "create") { failures++; Console.WriteLine("FAIL create without concurrency fields"); }
    else Console.WriteLine("PASS create without concurrency fields");
}
// Conflicting version fields must never reach a mutating repository.
foreach (var method in new[] { "update", "delete", "approve", "disapprove" })
foreach (var byKey in new[] { true, false })
{
    var suffix = method == "approve" ? "/approve" : method == "disapprove" ? "/disapprove" : "";
    var path = byKey ? "/api/qc/spec-bases-by-key" + suffix + "?serial=QA" : "/api/qc/spec-bases/QA" + suffix;
    var cases = new (string Label, string Body)[] {
        ("duplicate stamp", "{\"issueState\":0,\"dataStamp\":99,\"dataStamp\":0}"),
        ("case alias stamp", "{\"issueState\":0,\"DataStamp\":99,\"dataStamp\":0}"),
        ("escaped stamp", "{\"issueState\":0,\"dataSt\\u0061mp\":99,\"dataStamp\":0}"),
        ("duplicate state", "{\"issueState\":2,\"issueState\":0,\"dataStamp\":0}"),
        ("case alias state", "{\"IssueState\":2,\"issueState\":0,\"dataStamp\":0}"),
        ("escaped state", "{\"issueSt\\u0061te\":2,\"issueState\":0,\"dataStamp\":0}")
    };
    foreach (var (label, body) in cases)
    {
        Qc303Repository.Received = null;
        using var request = new HttpRequestMessage(method == "update" ? HttpMethod.Put : method == "delete" ? HttpMethod.Delete : HttpMethod.Post, path);
        request.Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
        using var response = await client.SendAsync(request);
        checks++;
        if (response.StatusCode != HttpStatusCode.BadRequest || Qc303Repository.Received is not null) { failures++; Console.WriteLine($"FAIL {label} {method} key={byKey} HTTP={(int)response.StatusCode}"); }
        else Console.WriteLine($"PASS {label} {method} key={byKey}");
    }
}
Qc303Repository.FailPostgres = true;
using (var failed = await client.PutAsJsonAsync("/api/qc/spec-bases-by-key?serial=QA", new { issueState=0, dataStamp=0 }))
{
    using var body = System.Text.Json.JsonDocument.Parse(await failed.Content.ReadAsStringAsync());
    var detail = body.RootElement.GetProperty("detail").GetString() ?? "";
    checks++;
    if (failed.StatusCode != HttpStatusCode.ServiceUnavailable || !detail.Contains("結果未確認") || detail.Contains("交易已取消")) { failures++; Console.WriteLine("FAIL database error message must not promise rollback"); }
    else Console.WriteLine("PASS database error message marks outcome unconfirmed");
}
Qc303Repository.FailPostgres = false;
await app.StopAsync();
Console.WriteLine($"RESULT {checks - failures}/{checks}, {failures} failures");
return failures == 0 ? 0 : 1;
