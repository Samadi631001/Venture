using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Compatibility;
namespace RiskManagement.Presentation.Facade.Contracts.Compatibility;
public interface ICompatibilityQueryFacade
{
    Task<Result<List<CompatibilityListDto>>> List();
    Task<Result<CompatibilityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<CompatibilityComboDto>>> GetForCombo();
}
