namespace RiskManagement.Domain.ComplexityAgg.Service;
public interface IComplexityService
{
    Task<bool> IsValidAsync(Complexity item);
}
