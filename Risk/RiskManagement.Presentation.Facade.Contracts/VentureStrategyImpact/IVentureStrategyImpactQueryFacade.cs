using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureStrategyImpact;
namespace RiskManagement.Presentation.Facade.Contracts.VentureStrategyImpact;
public interface IVentureStrategyImpactQueryFacade
{
    Task<Result<List<VentureStrategyImpactListDto>>> List();
    Task<Result<VentureStrategyImpactDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureStrategyImpactComboDto>>> GetForCombo();
}
