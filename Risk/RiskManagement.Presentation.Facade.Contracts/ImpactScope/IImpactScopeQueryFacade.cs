using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImpactScope;
namespace RiskManagement.Presentation.Facade.Contracts.ImpactScope;
public interface IImpactScopeQueryFacade
{
    Task<Result<List<ImpactScopeListDto>>> List();
    Task<Result<ImpactScopeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ImpactScopeComboDto>>> GetForCombo();
}
