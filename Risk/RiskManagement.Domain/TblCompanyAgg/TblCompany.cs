namespace RiskManagement.Domain.TblCompanyAgg;

public sealed class TblCompany : IArchiveRecord
{
    public int Id { get; set; }
    public string? CompanyName { get; set; }
    public bool? Active { get; set; }
}
