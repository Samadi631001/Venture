using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormAccess;
namespace RiskManagement.Presentation.Facade.Contracts.RiskFormAccess;
public interface IRiskFormAccessQueryFacade
{
    Task<Result<List<RiskFormAccessListDto>>> List();
    Task<Result<RiskFormAccessDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskFormAccessComboDto>>> GetForCombo();
}
