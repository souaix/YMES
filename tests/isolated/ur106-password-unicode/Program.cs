using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using YMes.Api.Data;
using YMes.Api.Endpoints;
using YMes.Api.Security;

var account = new AuthAccount("qa", "QA", "", true, false, 0, null);
var hasher = new PasswordHasher<AuthAccount>();
var repository = new AuthRepository(account with { PasswordHash = hasher.HashPassword(account, PasswordPolicy.NormalizeForHash("abc")) });
var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["YMES_ENVIRONMENT"] = "isolated" }).Build();
var services = new ServiceCollection().AddSingleton<IAuthenticationService, FakeAuthentication>().BuildServiceProvider();
var context = new DefaultHttpContext { RequestServices = services };
var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "qa")], "test"));
var dummy = new DummyPasswordHash(hasher.HashPassword(DummyPasswordHash.Account, "fixture"));
var login = typeof(AuthEndpoints).GetMethod("LoginAsync", BindingFlags.NonPublic | BindingFlags.Static)!;
var change = typeof(AuthEndpoints).GetMethod("ChangePasswordAsync", BindingFlags.NonPublic | BindingFlags.Static)!;
async Task<int> Run(MethodInfo method, params object[] args)
{
    var result = await (Task<IResult>)method.Invoke(null, args)!;
    return ((IStatusCodeHttpResult)result).StatusCode!.Value;
}
Task<int> Login(string input) => Run(login, new LoginRequest("qa", input), context, repository, hasher, dummy, config, CancellationToken.None);
Task<int> Change(string current, string next) => Run(change, new ChangePasswordRequest(current, next), principal, context, repository, hasher, config, CancellationToken.None);
void Assert(bool condition, string name) { if (!condition) throw new Exception("Failed: " + name); }

// Existing short passwords remain usable for login and old-password verification.
Assert(await Login("abc") == 200, "legacy short login");
Assert(await Change("abc", "1234") == 204, "legacy old password and four-character password");
Assert(await Login("1234") == 200, "four-character login");
Assert(await Change("1234", "abc") == 400, "three-character new password rejected");

var combining128 = string.Concat(Enumerable.Repeat("s\u0323\u0307", 128));
var composed128 = combining128.Normalize(System.Text.NormalizationForm.FormC);
Assert(combining128.Length > 256 && PasswordPolicy.CountCodePoints(combining128) > 128 && PasswordPolicy.CountCodePoints(composed128) == 128, "fixture covers pre-NFC limits");
Assert(await Change("1234", combining128) == 204, "decomposed input accepted after NFC");
Assert(await Login(combining128) == 200 && await Login(composed128) == 200, "canonical variants authenticate");
var emoji128 = string.Concat(Enumerable.Repeat("\U0001F642", 128));
Assert(await Change(composed128, emoji128) == 204 && await Login(emoji128) == 200, "128 non-BMP characters accepted");
Assert(await Change(emoji128, emoji128 + "x") == 400 && await Login(emoji128 + "x") == 400, "129 characters rejected");
var combiningThree = "e\u0301ab";
Assert(await Change(emoji128, combiningThree) == 400, "three normalized characters rejected");
Assert(await Change(emoji128, combiningThree + "c") == 204 && await Login(combiningThree + "c") == 200, "four normalized characters accepted");
Assert(await Change(combiningThree + "c", new string('x', PasswordPolicy.MaximumInputCodeUnits + 1)) == 400, "raw input cap on change");
Assert(await Login(new string('x', PasswordPolicy.MaximumInputCodeUnits + 1)) == 400, "raw input cap on login");
Assert(PasswordPolicy.TryNormalizeInput(new string('x', PasswordPolicy.MaximumInputCodeUnits), out var maximumRaw) && maximumRaw.Length == PasswordPolicy.MaximumInputCodeUnits, "raw input cap includes boundary");
Assert(await Change(new string('x', PasswordPolicy.MaximumInputCodeUnits + 1), "1234") == 400, "raw input cap on old password");
Assert(await Change("\ud800", "1234") == 400 && await Login("\ud800") == 400, "invalid UTF-16 rejected");
Console.WriteLine("UR106 isolated endpoint tests passed; no real services or credentials used.");

sealed class FakeAuthentication : IAuthenticationService
{
    public Task<AuthenticateResult> AuthenticateAsync(HttpContext context, string? scheme) => Task.FromResult(AuthenticateResult.NoResult());
    public Task ChallengeAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) => Task.CompletedTask;
    public Task ForbidAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) => Task.CompletedTask;
    public Task SignInAsync(HttpContext context, string? scheme, ClaimsPrincipal principal, AuthenticationProperties? properties) => Task.CompletedTask;
    public Task SignOutAsync(HttpContext context, string? scheme, AuthenticationProperties? properties) => Task.CompletedTask;
}
