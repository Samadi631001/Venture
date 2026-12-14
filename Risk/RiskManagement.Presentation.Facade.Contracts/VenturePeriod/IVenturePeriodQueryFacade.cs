using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePeriod;
namespace RiskManagement.Presentation.Facade.Contracts.VenturePeriod;
public interface IVenturePeriodQueryFacade
{
    Task<Result<List<VenturePeriodListDto>>> List();
    Task<Result<VenturePeriodDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VenturePeriodComboDto>>> GetForCombo();
}
