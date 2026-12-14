namespace RiskManagement.Domain.InternalRiskTypeAgg.Service;
public interface IInternalRiskTypeService
{
    Task<bool> IsValidAsync(InternalRiskType item);
}
