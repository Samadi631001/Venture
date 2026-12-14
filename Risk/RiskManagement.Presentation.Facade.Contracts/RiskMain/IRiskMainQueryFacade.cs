using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskMain;
namespace RiskManagement.Presentation.Facade.Contracts.RiskMain;
public interface IRiskMainQueryFacade
{
    Task<Result<List<RiskMainListDto>>> List();
    Task<Result<RiskMainDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskMainComboDto>>> GetForCombo();
}
