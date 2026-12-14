using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Impact;
namespace RiskManagement.Presentation.Facade.Contracts.Impact;
public interface IImpactQueryFacade
{
    Task<Result<List<ImpactListDto>>> List();
    Task<Result<ImpactDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ImpactComboDto>>> GetForCombo();
}
