namespace YMes.Api.Ems;

// Candidate source deliberately unregistered until target schema and scope are verified.
public interface IEs108MappingReadSource
{
    Task<IReadOnlyList<Es108EquipmentRow>> EquipmentAsync(Es108EquipmentQuery query,CancellationToken ct);
    Task<IReadOnlyList<Es108MappingRow>> DetailsAsync(string equipmentNo,Es108ReadPage page,CancellationToken ct);
}
public sealed record Es108ReadPage(int Page,int PageSize)
{
    public int Offset=>checked((Page-1)*PageSize);
    public int Limit=>PageSize+1;
}
public sealed record Es108EquipmentQuery(string? EquipmentType,string? EquipmentNo,string? CapItem,Es108ReadPage Page);
public sealed record Es108EquipmentRow(string EquipmentNo,bool TypeMatched,bool CapItemMatched);
public sealed record Es108MappingRow(string EquipmentNo,string CapItem,string CondOperand,string CapValue,int OpenStatus,
    string Creator,DateTime CreateDate,string? Description,string? Reviser,DateTime? ReviseDate);
