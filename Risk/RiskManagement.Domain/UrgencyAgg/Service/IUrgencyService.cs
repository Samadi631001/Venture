namespace RiskManagement.Domain.UrgencyAgg.Service;
public interface IUrgencyService
{
    Task<bool> IsValidAsync(Urgency item);
}
