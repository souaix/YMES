using MES.Contracts;

// Test-only in-memory substitute for the sealed production repository. This project has
// no Npgsql or production repository reference, and these methods cannot connect to a DB.
namespace MES.Api.Data;

public sealed class PostgresEquipmentVendorRepository
{
    private int mutations;
    public int Mutations => Volatile.Read(ref mutations);
    public string? LastActor { get; private set; }
    private static EquipmentVendorDto Vendor(string no) => new() { VendorNo = no, VendorName = "Synthetic vendor" };
    private static EquipmentVendorContactorDto Contact(string no, string contact) => new() { VendorNo = no, ContactorName = contact };
    private void Note(string? actor = null) { Interlocked.Increment(ref mutations); LastActor = actor; }
    public IReadOnlyList<EquipmentVendorDto> List(string? keyword, int? state) => [Vendor("QA")];
    public EquipmentVendorDto Get(string no) => Vendor(no);
    public IReadOnlyList<EquipmentVendorContactorDto> Contactors(string no) => [Contact(no, "QA-CONTACT")];
    public EquipmentVendorDto Create(EquipmentVendorWriteRequest request, string actor) { Note(actor); return Vendor(request.VendorNo); }
    public EquipmentVendorDto Update(string no, EquipmentVendorWriteRequest request, string actor) { Note(actor); return Vendor(no); }
    public void Approve(string no, long stamp, string actor) => Note(actor);
    public void Delete(string no, int state, long stamp) => Note();
    public EquipmentVendorContactorDto CreateContactor(string no, EquipmentVendorContactorWriteRequest request, string actor) { Note(actor); return Contact(no, request.ContactorName); }
    public EquipmentVendorContactorDto UpdateContactor(string no, string contact, EquipmentVendorContactorWriteRequest request, string actor) { Note(actor); return Contact(no, contact); }
    public void DeleteContactor(string no, string contact, long stamp) => Note();
}
