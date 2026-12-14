using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureProbability;
namespace RiskManagement.Presentation.Facade.Contracts.VentureProbability;
public interface IVentureProbabilityQueryFacade
{
    Task<Result<List<VentureProbabilityListDto>>> List();
    Task<Result<VentureProbabilityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureProbabilityComboDto>>> GetForCombo();
}
