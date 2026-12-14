namespace RiskManagement.Domain.AffectDomainAgg.Service;
public interface IAffectDomainService
{
    Task<bool> IsValidAsync(AffectDomain item);
}
