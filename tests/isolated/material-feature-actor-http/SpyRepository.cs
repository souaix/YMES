using MES.Contracts;

namespace MES.Api.Controllers { public sealed record MasterDataCommandRequest(int DataStamp); }
namespace MES.Api.Data
{
    public sealed class PostgresMasterDataRepository
    {
        private void Mark(string actor){Calls++;LastActor=actor;}
        public int Calls { get; private set; }
        public int LastStamp { get; private set; }
        public string LastActor { get; private set; } = "";
        public void DeleteMaterialProperty(string no,string property,int stamp,string actor) { Calls++; LastStamp=stamp; LastActor=actor; }
        public void DeleteMaterialVendor(string no,string vendor,int stamp,string actor) { Calls++; LastStamp=stamp; LastActor=actor; }
        public IReadOnlyList<MaterialPropertyDto> GetMaterialProperties(string no) { Calls++; return []; }
        public IReadOnlyList<MaterialVendorDto> GetMaterialVendors(string no) { Calls++; return []; }
        public IReadOnlyList<MaterialOptionDto> GetMaterialTypes()=>throw new NotImplementedException();
        public IReadOnlyList<MaterialOptionDto> GetMaterialUnits()=>throw new NotImplementedException();
        public IReadOnlyList<MaterialOptionDto> GetMaterialUnitTypes()=>throw new NotImplementedException();
        public MaterialPropertyDto SaveMaterialProperty(string no,MaterialPropertyWriteRequest request,string actor){Mark(actor);return null!;}
        public MaterialPropertyDto ApproveMaterialProperty(string no,string property,int stamp,string actor){Mark(actor);return null!;}
        public MaterialQCItemsDto GetMaterialQCItems(string no)=>throw new NotImplementedException();
        public MaterialQCItemLibraryDto GetMaterialQCItemLibrary(string no)=>throw new NotImplementedException();
        public void SaveMaterialQCItems(string no,MaterialQCItemsWriteRequest request,string actor){Mark(actor);}
        public MaterialVendorDto SaveMaterialVendor(string no,MaterialVendorWriteRequest request,string actor,bool update){Mark(actor);return null!;}
        public MaterialGumHourDto GetMaterialGumHour(string no)=>throw new NotImplementedException();
        public MaterialGumHourDto SaveMaterialGumHour(string no,MaterialGumHourWriteRequest request,string actor){Mark(actor);return null!;}
        public string Mode { get; set; } = "normal";
        public List<string> SimulatedCommitted { get; } = [];
        public void Reset(string mode) { Mode=mode; SimulatedCommitted.Clear(); }
        public MaterialDto CreateMaterial(MaterialWriteRequest request,string actor)
        {
            Mark(actor); SimulatedCommitted.Add(request.MaterialNo);
            if(Mode=="postcommit-rule" && request.MaterialNo=="QA-1") throw new MasterDataRuleException(404,"模擬提交後讀取失敗");
            if(Mode=="postcommit-error" && request.MaterialNo=="QA-2") throw new InvalidOperationException("模擬提交後非規則例外");
            return new MaterialDto { MaterialNo=request.MaterialNo, MaterialName=request.MaterialName, MaterialType=request.MaterialType, UnitNo=request.UnitNo };
        }
        public string ResolveMaterialUnitType(string unit)=>throw new NotImplementedException();
    }
}
