namespace RiskManagement.Domain.RiskTypeAgg.Service;

public class RiskTypeService(IRiskTypeRepository repository, IPositionContext current) : IRiskTypeService
{
    public Task<bool> IsDuplicate(string value, int exceptId) =>
        repository.ExistsAsync(x => x.PositionGuid == current.PositionGuid && x.Id != exceptId && x.Title == value.Trim());
    public bool HasHistory(RiskType item) => item.HasLegacyReferences;
}
