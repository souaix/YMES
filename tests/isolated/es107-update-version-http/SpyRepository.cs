namespace Npgsql { public class NpgsqlException : Exception { } }
namespace YMes.Api.Ems {
public sealed record EquipmentCapabilityBasisFilter(int IssueState,string? CapItem,int Page,int PageSize);
public sealed record EquipmentCapabilityBasisCreateRequest(string? CapItem,string? Description);
public sealed record EquipmentCapabilityBasisDeleteRequest(IReadOnlyList<EquipmentCapabilityBasisDeleteItemRequest>? Items);
public sealed record EquipmentCapabilityBasisDeleteItemRequest(string? CapItem,int? IssueState,long? DataStamp);
public sealed class EquipmentCapabilityBasisRuleException(int statusCode,string message) : Exception(message) { public int StatusCode {get;}=statusCode; }
public sealed class EquipmentCapabilityBasisRepository {
    public int Calls; public long Stamp; public string? Actor; public string? Description;
    public object Search(EquipmentCapabilityBasisFilter f){Calls++;return new {items=Array.Empty<object>()};}
    public object Create(EquipmentCapabilityBasisCreateRequest r,string actor){Calls++;Actor=actor;return new {r.CapItem,r.Description};}
    public object Update(string key,EquipmentCapabilityBasisUpdateRequest r,string actor){Calls++;Stamp=r.DataStamp;Actor=actor;Description=r.Description;return new {capItem=key,r.Description,r.DataStamp};}
    public object Delete(EquipmentCapabilityBasisDeleteRequest r,string actor){Calls++;Actor=actor;return new {processedCount=r.Items?.Count??0};}
}}
