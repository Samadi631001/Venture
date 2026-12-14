using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Urgency;
namespace RiskManagement.Presentation.Facade.Contracts.Urgency;
public interface IUrgencyQueryFacade
{
    Task<Result<List<UrgencyListDto>>> List();
    Task<Result<UrgencyDetailDto>> GetDetails(Guid guid);
    Task<Result<List<UrgencyComboDto>>> GetForCombo();
}
