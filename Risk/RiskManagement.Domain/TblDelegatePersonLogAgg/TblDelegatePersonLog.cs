namespace RiskManagement.Domain.TblDelegatePersonLogAgg;

public sealed class TblDelegatePersonLog : IArchiveRecord
{
    public int Id { get; set; }
    public int? TblDelegatePersonFkey { get; set; }
    public string? TblDelegatePersonStartDate { get; set; }
    public string? TblDelegatePersonEndDate { get; set; }
    public int? DelegatePersonelID { get; set; }
    public int? CurrentPersonelID { get; set; }
    public string? ChangeDate { get; set; }
    public byte? ActionChange { get; set; }
    public int? PersoneliNo { get; set; }
}
