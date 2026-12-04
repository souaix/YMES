using MES.Contracts;
namespace MES.Api.Data;

public static class Spy
{
    public static int Calls; public static int? State; public static long Stamp;
    public static void Hit(int? state,long stamp) { Calls++; State=state; Stamp=stamp; }
}
public sealed class PostgresSmdRepository
{
    public IReadOnlyList<SmdComputerAreaDto> ListComputerAreas(string? a,string? b)=>[];
    public IReadOnlyList<SmdPdLineBasisDto> ListPdLineBasis(string? a) { Spy.Calls++;return []; }
    public SmdPdLineBasisOptionsDto PdLineBasisOptions()=>throw new NotImplementedException();
    public SmdPdLineBasisDto CreatePdLineBasis(SmdPdLineBasisWriteRequest a,string b)=>throw new NotImplementedException();
    public SmdPdLineBasisDto UpdatePdLineBasis(string a,int b,long c,SmdPdLineBasisWriteRequest d,string e)=>throw new NotImplementedException();
    public void DeletePdLineBasis(string a,int state,long stamp,string actor)=>Spy.Hit(state,stamp);
    public SmdPdLineBasisDto ApprovePdLineBasis(string a,int b,long c,string d)=>throw new NotImplementedException();
    public SmdComputerAreaDto CreateComputerArea(SmdComputerAreaWriteRequest a,string b)=>throw new NotImplementedException();
    public SmdComputerAreaDto UpdateComputerArea(string a,string b,long c,SmdComputerAreaUpdateRequest d,string e)=>throw new NotImplementedException();
    public void DeleteComputerArea(string a,string b)=>throw new NotImplementedException();
    public SmdComputerAreaDto CopyComputerArea(SmdComputerAreaCopyRequest a,string b)=>throw new NotImplementedException();
}
public sealed class PostgresSmdAreaInventoryRepository
{
    public IReadOnlyList<SmdAreaInventoryDto> ListAreaInventories(string? a) { Spy.Calls++;return []; }
    public SmdAreaLayoutRelationsDto ListAreaRelations(string a)=>throw new NotImplementedException();
    public SmdAreaInventoryDto CreateAreaInventory(SmdAreaInventoryWriteRequest a,string b)=>throw new NotImplementedException();
    public SmdAreaInventoryDto UpdateAreaInventory(string a,string b,string? c,long d,SmdAreaInventoryUpdateRequest e,string f)=>throw new NotImplementedException();
    public void DeleteAreaInventory(string a,string b,string? c,long stamp)=>Spy.Hit(null,stamp);
}
public sealed class PostgresSmdAreaBasisRepository
{
    public IReadOnlyList<SmdAreaBasisDto> ListAreas(string? a,string? b,int? c,int? d) { Spy.Calls++;return []; }
    public SmdAreaBasisOptionsDto Options()=>throw new NotImplementedException();
    public SmdAreaBasisDto Create(SmdAreaBasisWriteRequest a,string b)=>throw new NotImplementedException();
    public SmdAreaBasisDto Update(string a,long stamp,SmdAreaBasisWriteRequest c,string actor)
    {
        Spy.Hit(null,stamp);
        return new SmdAreaBasisDto{AreaNo="QA-A",AreaName="QA",AreaType=0,AreaClass=0,FactoryNo="QA",Creator=actor,IssueState=0,AreaCompose=0};
    }
    public void Delete(string a,int state,long stamp,string actor)=>Spy.Hit(state,stamp);
    public SmdAreaBasisDto Approve(string a,long b)=>throw new NotImplementedException();
}
public sealed class PostgresSmdFactoryBasisRepository
{
    public IReadOnlyList<SmdFactoryBasisDto> List(string? a) { Spy.Calls++;return []; }
    public SmdFactoryBasisDto Create(SmdFactoryBasisWriteRequest a,string b)=>throw new NotImplementedException();
    public SmdFactoryBasisDto Update(string a,int b,long c,SmdFactoryBasisWriteRequest d,string e)=>throw new NotImplementedException();
    public void Delete(string a,int state,long stamp)=>Spy.Hit(state,stamp);
    public SmdFactoryBasisDto Approve(string a,SmdFactoryBasisExpectedRequest b,string c)=>throw new NotImplementedException();
}
public sealed class PostgresSmdLocatorBasisRepository
{
    public IReadOnlyList<SmdLocatorBasisDto> List(string? a) { Spy.Calls++;return []; }
    public SmdLocatorBasisOptionsDto Options()=>throw new NotImplementedException();
    public SmdLocatorBasisDto Create(SmdLocatorBasisWriteRequest a,string b)=>throw new NotImplementedException();
    public SmdLocatorBasisDto Update(string a,string b,int c,long d,SmdLocatorBasisWriteRequest e,string f)=>throw new NotImplementedException();
    public void Delete(string a,string b,int state,long stamp,string actor)=>Spy.Hit(state,stamp);
    public SmdLocatorBasisDto Approve(string a,string b,int c,long d)=>throw new NotImplementedException();
}
