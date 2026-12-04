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
    public EquipmentVendorDto Create(EquipmentVendorWriteRequest a,string b){Calls++;Stamp=a.DataStamp;Actor=b;return new(){VendorNo=a.VendorNo,VendorName=a.VendorName};}
    public EquipmentVendorDto Update(string a,EquipmentVendorWriteRequest b,string c){Calls++;Stamp=b.DataStamp;Actor=c;return new(){VendorNo=b.VendorNo,VendorName=b.VendorName};}
    public void Approve(string a,long stamp,string actor){Calls++;Stamp=stamp;Actor=actor;}
    public void Delete(string a,int state,long stamp){Calls++;State=state;Stamp=stamp;}
    public EquipmentVendorContactorDto CreateContactor(string a,EquipmentVendorContactorWriteRequest b,string c){Calls++;Stamp=b.DataStamp;Actor=c;return new(){VendorNo=b.VendorNo,ContactorName=b.ContactorName};}
    public EquipmentVendorContactorDto UpdateContactor(string a,string b,EquipmentVendorContactorWriteRequest c,string d){Calls++;Stamp=c.DataStamp;Actor=d;return new(){VendorNo=c.VendorNo,ContactorName=c.ContactorName};}
    public void DeleteContactor(string a,string b,long stamp){Calls++;State=null;Stamp=stamp;}
}
