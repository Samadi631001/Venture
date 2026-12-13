namespace RiskManagement.Domain.RiskTypeAgg.Service;
public interface IRiskTypeService
{
    Task<bool> IsDuplicate(string value, int exceptId);
    bool HasHistory(RiskType item);
}
