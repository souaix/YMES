using MES.Contracts;
namespace MES.Api.Data;
public sealed class PostgresEquipmentVendorRepository
{
    public int Calls {get;private set;}
    public int? State {get;private set;}
    public long Stamp {get;private set;}
    public string? Actor {get;private set;}
    public IReadOnlyList<EquipmentVendorDto> List(string? keyword,int? state){Calls++;return [];}
    public EquipmentVendorDto Get(string no)=>throw new NotImplementedException();
    public IReadOnlyList<EquipmentVendorContactorDto> Contactors(string no){Calls++;return [];}
    public EquipmentVendorDto Create(EquipmentVendorWriteRequest a,string b)=>throw new NotImplementedException();
    public EquipmentVendorDto Update(string a,EquipmentVendorWriteRequest b,string c)=>throw new NotImplementedException();
    public void Approve(string a,long stamp,string actor){Calls++;Stamp=stamp;Actor=actor;}
    public void Delete(string a,int state,long stamp){Calls++;State=state;Stamp=stamp;}
    public EquipmentVendorContactorDto CreateContactor(string a,EquipmentVendorContactorWriteRequest b,string c)=>throw new NotImplementedException();
    public EquipmentVendorContactorDto UpdateContactor(string a,string b,EquipmentVendorContactorWriteRequest c,string d)=>throw new NotImplementedException();
    public void DeleteContactor(string a,string b,long stamp){Calls++;State=null;Stamp=stamp;}
}
