namespace RiskManagement.Domain.ImediacyAgg.Service;
public interface IImediacyService
{
    Task<bool> IsValidAsync(Imediacy item);
}
