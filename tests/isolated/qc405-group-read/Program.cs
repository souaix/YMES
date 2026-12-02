using NpgsqlTypes;
using Qc405GroupRead;

var checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
var fake = new FakeSource(); var permission = new FakePermission();
var sample = new GroupRow("QA-01", "QA", null, null, null, null, -1, null, null, null);
Check((await Handler.ReadAsync(null, null, null, permission, fake)).Status == 401 && fake.Calls == 0, "anonymous blocked before source");
Check((await Handler.ReadAsync(" ", null, null, permission, fake)).Status == 401 && fake.Calls == 0, "blank actor blocked");
Check((await Handler.ReadAsync("QA", null, null)).Status == 503, "missing gate and source fail closed");
Check((await Handler.ReadAsync("QA", null, null, permission, null)).Status == 503, "missing source fail closed");
permission.Allow = false;
Check((await Handler.ReadAsync("QA", null, null, permission, fake)).Status == 403 && fake.Calls == 0, "denial before source");
permission.Allow = true; permission.Throw = true;
Check((await Handler.ReadAsync("QA", null, null, permission, fake)).Status == 503 && fake.Calls == 0, "gate failure closed");
permission.Throw = false;
Check((await Handler.ReadAsync("QA", "Description", "x", permission, fake)).Status == 400 && fake.Calls == 0, "field allowlist");
Check((await Handler.ReadAsync("QA", null, "x", permission, fake)).Status == 400 && fake.Calls == 0, "search without field rejected");
Check((await Handler.ReadAsync("QA", "GroupNo", new string('x', 201), permission, fake)).Status == 400, "search length bounded");
Check((await Handler.ReadAsync("QA", "GroupNo", "a\0b", permission, fake)).Status == 400, "NUL rejected");
Check((await Handler.ReadAsync("QA", "GroupNo", "\ud800", permission, fake)).Status == 400, "isolated high surrogate rejected");
Check((await Handler.ReadAsync("QA", "GroupNo", "\udc00", permission, fake)).Status == 400, "isolated low surrogate rejected");
fake.Rows = [sample];
var one = await Handler.ReadAsync("QA", "GroupNo", "😀%_", permission, fake);
Check(one.Status == 200 && fake.Last?.Search == "😀%_" && one.Rows?.Single() == sample, "valid non-BMP and literal wildcard input preserved");
Check((await Handler.ReadAsync("QA", null, null, permission, fake)).Rows?.Single().DataStamp is null, "nullable stamp preserved");
fake.Rows = Enumerable.Repeat(sample, 500).ToArray();
Check((await Handler.ReadAsync("QA", null, null, permission, fake)).Rows?.Count == 500, "500 accepted");
fake.Rows = Enumerable.Repeat(sample, 501).ToArray(); var overflow = await Handler.ReadAsync("QA", null, null, permission, fake);
Check(overflow.Status == 413 && overflow.Rows is null, "501 rejected without partial output");
fake.Throw = true;
Check((await Handler.ReadAsync("QA", null, null, permission, fake)).Status == 503, "source error hidden");
fake.Throw = false;
using var cancelled = new CancellationTokenSource(); cancelled.Cancel(); fake.Cancel = true;
var propagated = false; try { await Handler.ReadAsync("QA", null, null, permission, fake, cancelled.Token); } catch (OperationCanceledException) { propagated = true; }
Check(propagated, "cancellation propagated");
var needle = "x%' OR 1=1 --_";
using var command = CommandFactory.Create(new(needle));
Check(!command.CommandText.Contains(needle, StringComparison.Ordinal) && command.CommandText.Contains("@search", StringComparison.Ordinal), "query remains fixed");
Check(command.CommandText.Contains("position(", StringComparison.OrdinalIgnoreCase) && command.CommandText.Contains("LIMIT 501", StringComparison.Ordinal), "literal search and bounded SQL");
Check(command.Parameters["search"].NpgsqlDbType == NpgsqlDbType.Varchar && (string)command.Parameters["search"].Value! == needle, "typed parameter preserves special characters");
Console.WriteLine($"{checks} assertions passed; no production service or database contacted.");

sealed class FakePermission : IPermission
{
    public bool Allow = true, Throw;
    public Task<bool> CanReadAsync(string actor, CancellationToken token) => Throw ? throw new InvalidOperationException("private failure") : Task.FromResult(Allow);
}
sealed class FakeSource : ISource
{
    public IReadOnlyList<GroupRow> Rows = []; public ReadQuery? Last; public int Calls; public bool Throw, Cancel;
    public Task<IReadOnlyList<GroupRow>> ReadAsync(ReadQuery query, CancellationToken token)
    {
        Calls++; Last = query;
        if (Cancel) token.ThrowIfCancellationRequested();
        if (Throw) throw new InvalidOperationException("private DB failure");
        return Task.FromResult(Rows);
    }
}
