using System.Globalization;
using Npgsql;
using NpgsqlTypes;

namespace Ss502FilterAst;

// Synthetic candidate: these names are fixed compile-time fixtures, not production function/table mappings.
public abstract record Node;
public sealed record Compare(string Field, string Operator, string Value) : Node;
public sealed record Group(bool Or, IReadOnlyList<Node> Children) : Node;
public interface IAcl { Task<bool> AllowAsync(string actor, string function, CancellationToken ct); }
public sealed record Result(int Status, NpgsqlCommand? Command = null);

public static class Handler
{
    private const int MaxDepth = 4, MaxNodes = 20;
    public static async Task<Result> Build(string? actor, string function, Node? filter, IAcl acl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(actor)) return new(401);
        try
        {
            if (!await acl.AllowAsync(actor, function, ct)) return new(403);
            string? table = function switch { "QA_A" => "\"QA\".\"mock_a\"", "QA_B" => "\"QA\".\"mock_b\"", _ => null };
            if (table is null || filter is null) return new(400);
            var cmd = new NpgsqlCommand();
            try
            {
                var count = 0;
                var sql = Render(filter, cmd, 0, ref count);
                cmd.CommandText = $"SELECT \"id\", \"state\" FROM {table} WHERE {sql} ORDER BY \"id\" COLLATE \"C\" LIMIT 101";
                cmd.CommandTimeout = 5;
                return new(200, cmd);
            }
            catch (ArgumentException) { cmd.Dispose(); return new(400); }
            catch { cmd.Dispose(); throw; }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return new(503); }
    }
    private static string Render(Node node, NpgsqlCommand cmd, int depth, ref int count)
    {
        if (depth > MaxDepth || ++count > MaxNodes) throw new ArgumentException();
        if (node is Group g)
        {
            if (g.Children is null || g.Children.Count == 0 || g.Children.Count > MaxNodes) throw new ArgumentException();
            var parts = new List<string>();
            foreach (var child in g.Children) { if (child is null) throw new ArgumentException(); parts.Add(Render(child, cmd, depth + 1, ref count)); }
            return "(" + string.Join(g.Or ? " OR " : " AND ", parts) + ")";
        }
        if (node is not Compare c || c.Value is null || c.Value.Length > 128 || !Valid(c.Value)) throw new ArgumentException();
        var name = "p" + cmd.Parameters.Count.ToString(CultureInfo.InvariantCulture);
        if (c.Field == "id" && (c.Operator == "eq" || c.Operator == "contains"))
        {
            cmd.Parameters.AddWithValue(name, NpgsqlDbType.Text, c.Value);
            return c.Operator == "eq" ? $"\"id\" = @{name}" : $"position(@{name} in \"id\") > 0";
        }
        if (c.Field == "state" && c.Operator == "eq" && int.TryParse(c.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var state) && state is >= -1 and <= 2)
        {
            cmd.Parameters.AddWithValue(name, NpgsqlDbType.Integer, state);
            return $"\"state\" = @{name}";
        }
        throw new ArgumentException();
    }
    private static bool Valid(string value)
    {
        for (int i=0; i<value.Length; i++)
        {
            if (value[i] == '\0') return false;
            if (char.IsHighSurrogate(value[i])) { if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false; }
            else if (char.IsLowSurrogate(value[i])) return false;
        }
        return true;
    }
}
