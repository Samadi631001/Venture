namespace RiskManagement.Domain.PersonelJobAgg;

public sealed class PersonelJob : IArchiveRecord
{
    public int Id { get; set; }
    public int? PersonelFkey { get; set; }
    public int? JobsFkey { get; set; }
}
