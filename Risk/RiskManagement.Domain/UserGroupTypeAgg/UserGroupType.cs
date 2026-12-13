namespace RiskManagement.Domain.UserGroupTypeAgg;

public sealed class UserGroupType : IArchiveRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public byte? SystemId { get; set; }
}
