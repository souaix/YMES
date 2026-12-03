using System.Collections;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using YMes.Api.Wip;

// Pure source-linked helper only: this process does not create a data source,
// connect to a database, start a server, or use any external credentials.
var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../.."));
var repo = Path.Combine(root, "src/YMes.Api/Wip/Wp305EquipmentOnlineQcRepository.cs");
var models = Path.Combine(root, "src/YMes.Api/Wip/Wp305EquipmentOnlineQcModels.cs");
string Hash(string file) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant();
var repoSha = Hash(repo);
var modelsSha = Hash(models);
string[] repoShas = ["70e3c844f0d65bee193ab791dafe6806d5a14ce2428ad811290e49917ca5b996", "8ac37ae69fa5509b0a2cea65236f0a4a717544764fa55a6f37661cee6f9b1e0f"];
string[] modelShas = ["7bcd988ec1146ead71ba9be6476e2e6e47a5414446d1b169eb1ad005806bc995", "ff165141bdbfa25d44a1b08e6f16780654ee921876cea7326911475b1b39ebf2"];
if (!repoShas.Contains(repoSha, StringComparer.Ordinal) || !modelShas.Contains(modelsSha, StringComparer.Ordinal))
    throw new Exception("source SHA differs; inspect and explicitly update test before running");
var calculate = typeof(Wp305EquipmentOnlineQcRepository).GetMethod("Calculate", BindingFlags.NonPublic | BindingFlags.Static)
    ?? throw new Exception("Calculate helper not found");
int count = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception("FAIL " + label); count++; Console.WriteLine("PASS " + label); }
(int Result, string? SavedInput) Run(int type, string? input, string? std = null, string? min = null, string? max = null, string? choice = null)
{
    var spec = new Wp305QcListDetail(1, "SYNTHETIC", type, 1, std, min, max, null, null);
    var reading = new Wp305InspectionInput { QcOrder = 1, InputValue = input, MessageChoice = choice };
    try
    {
        var result = (IEnumerable)calculate.Invoke(null, [new[] { spec }, new[] { reading }])!;
        var output = result.Cast<object>().Single();
        var outputType = output.GetType();
        return ((int)outputType.GetProperty("QcResult")!.GetValue(output)!, (string?)outputType.GetProperty("InputValue")!.GetValue(output));
    }
    catch (TargetInvocationException e) { throw e.InnerException ?? e; }
}
const string exact = "1";
const string above = "1.00000000000000000000000000001";
// Check mathematical ordering using integers, not decimal's rounded parser.
var digits = BigInteger.Parse(above.Replace(".", ""), CultureInfo.InvariantCulture);
Check(digits > BigInteger.Pow(10, above.Length - above.IndexOf('.') - 1), "synthetic input is mathematically greater than 1");
Check(above.Length <= 50, "synthetic input fits current InputValue length validation");
Check(Run(0, "1", std: exact).Result == 0, "short exact standard is OK");
Check(Run(0, "1.1", std: exact).Result == 1, "short unequal standard is NG");
Check(Run(1, "1", min: "0", max: "1").Result == 0, "short upper endpoint is inclusive");
Check(Run(1, "1.1", min: "0", max: "1").Result == 1, "short input above upper bound is NG");
Check(Run(0, "", std: exact).Result == -1, "blank measurement remains incomplete");
Check(Run(2, null, choice: "Y").Result == 0 && Run(2, null, choice: "N").Result == 1, "message choices remain distinct");
var equality = Run(0, above, std: exact);
Check(equality.Result == 0 && equality.SavedInput == above, "observed: long input above standard reports OK and preserves input text");
var range = Run(1, above, min: "0", max: exact);
Check(range.Result == 0 && range.SavedInput == above, "observed: long input above upper bound reports OK and preserves input text");
Console.WriteLine($"PASS {count} pure Calculate checks; source repo={repoSha}, models={modelsSha}; no database");
