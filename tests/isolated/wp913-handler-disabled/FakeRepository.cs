using System.Text.Json;

namespace YMes.Api.Wip;

// Compile-time double for the actual controller's concrete dependency.
// No connection string, database provider or production repository is used.
public sealed class Wp913LotPropertyAdjustRepository
{
    public int ReadCalls { get; private set; }
    private int writeCalls;
    public int WriteCalls => Volatile.Read(ref writeCalls);
    public string? LastLot { get; private set; }
    public Task<Wp913LotDto> LotAsync(string lot, CancellationToken ct)
    { ReadCalls++; LastLot = lot; return Task.FromResult(new Wp913LotDto(lot)); }
    public Task<Wp913Page<Wp913PropertyDto>> LotPropertiesAsync(string lot, int page, int size, CancellationToken ct)
    { ReadCalls++; LastLot = lot; return Task.FromResult(new Wp913Page<Wp913PropertyDto>([new("QA-P")], page, size, false)); }
    public Task<Wp913Page<Wp913ComponentDto>> ComponentsAsync(string lot, int page, int size, CancellationToken ct)
    { ReadCalls++; LastLot = lot; return Task.FromResult(new Wp913Page<Wp913ComponentDto>([new("QA-C")], page, size, false)); }
    public Task<Wp913Page<Wp913PropertyDto>> ComponentPropertiesAsync(string lot, string component, int page, int size, CancellationToken ct)
    { ReadCalls++; LastLot = lot; return Task.FromResult(new Wp913Page<Wp913PropertyDto>([new(component)], page, size, false)); }
    public Task<Wp913Page<Wp913PropertyDefinitionDto>> DefinitionsAsync(string? kind, string? search, int page, int size, CancellationToken ct)
    { ReadCalls++; return Task.FromResult(new Wp913Page<Wp913PropertyDefinitionDto>([new("QA-D")], page, size, false)); }

    public Task<Wp913MutationResult> AddAsync(Wp913PropertyChange request, string actor, string? address, CancellationToken ct) => Write();
    public Task<Wp913MutationResult> EditAsync(Wp913PropertyChange request, string actor, string? address, CancellationToken ct) => Write();
    public Task<Wp913MutationResult> DeleteAsync(Wp913PropertyChange request, string actor, string? address, CancellationToken ct) => Write();
    private Task<Wp913MutationResult> Write() { Interlocked.Increment(ref writeCalls); throw new InvalidOperationException("Fake writer must never be called"); }
}
public sealed record Wp913LotDto(string LotNo);
public sealed record Wp913PropertyDto(string PropertyNo);
public sealed record Wp913ComponentDto(string ComponentNo);
public sealed record Wp913PropertyDefinitionDto(string PropertyNo);
public sealed record Wp913Page<T>(IReadOnlyList<T> Items, int Page, int PageSize, bool HasMore);
public sealed record Wp913PropertyChange(string? Kind, string? LotNo, string? ComponentNo,
    string? PropertyNo, string? PropertyValue, string? Reason, JsonElement ExpectedValue, string? Version = null, string? ParentVersion = null);
public sealed record Wp913MutationResult(string Kind);
public sealed class Wp913RuleException(int statusCode, string message) : Exception(message)
{ public int StatusCode { get; } = statusCode; }
