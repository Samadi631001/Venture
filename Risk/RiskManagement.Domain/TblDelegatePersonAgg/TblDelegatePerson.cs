namespace RiskManagement.Domain.TblDelegatePersonAgg;

public sealed class TblDelegatePerson : IArchiveRecord
{
    public int Id { get; set; }
    public short? PType { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int? DelegatePersonelID { get; set; }
    public int? CurrentPersonelID { get; set; }
}
