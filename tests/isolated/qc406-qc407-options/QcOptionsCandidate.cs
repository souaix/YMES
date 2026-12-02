// Standalone, unregistered contract candidate. A production implementation must
// supply independently queried, authorized sources; the existing OptionsAsync
// aggregates all three and cannot implement independent failure semantics.
using System.Text.Json;

namespace QcOptionsCandidate;

public enum GroupKind { First, Final }
public enum OptionKind { MachineClasses, Operations, HoldGroups }
public sealed record MachineClass(string MClassNo, string? Description);
public sealed record Operation(string OpNo, string? OpName);
public sealed record HoldGroup(string GroupNo, string GroupName, string? Description);
public interface IOptionSource
{
    Task<IReadOnlyList<MachineClass>> MachineClasses(CancellationToken ct);
    Task<IReadOnlyList<Operation>> Operations(CancellationToken ct);
    Task<IReadOnlyList<HoldGroup>> HoldGroups(CancellationToken ct);
}
// Never use test authorization as production FunctionKey/data ACL.
public interface IOptionAuthorization
{
    Task<bool> MayRead(GroupKind group, OptionKind option, CancellationToken ct);
}
public sealed record OptionResponse(int Status, string Body);
public sealed class OptionsHandler(IOptionSource source, IOptionAuthorization authorization)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public async Task<OptionResponse> Get(GroupKind group, OptionKind option, string? state, CancellationToken ct)
    {
        if (!Enum.IsDefined(group) || !Enum.IsDefined(option)) return new(404, "");
        try
        {
            if (!await authorization.MayRead(group, option, ct)) return new(403, "");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception) { return new(503, ""); } // fail closed if policy is unavailable
        if (state != "2") return new(400, "");
        try
        {
            // Each method must apply IssueState=2, server-side scope and a 500+1
            // bound before returning. No peer options are loaded here.
            return option switch
            {
                OptionKind.MachineClasses => Encode(await source.MachineClasses(ct)),
                OptionKind.Operations => Encode(await source.Operations(ct)),
                OptionKind.HoldGroups => Encode(await source.HoldGroups(ct)),
                _ => new(404, "")
            };
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception) { return new(503, ""); } // no internals or partial data
    }
    private static OptionResponse Encode<T>(IReadOnlyList<T> rows) =>
        rows.Count > 500 ? new(422, "") : new(200, JsonSerializer.Serialize(rows, Json));
}
