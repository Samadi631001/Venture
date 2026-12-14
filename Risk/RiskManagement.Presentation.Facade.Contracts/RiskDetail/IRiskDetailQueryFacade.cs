using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskDetail;
namespace RiskManagement.Presentation.Facade.Contracts.RiskDetail;
public interface IRiskDetailQueryFacade
{
    Task<Result<List<RiskDetailListDto>>> List();
    Task<Result<RiskDetailDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskDetailComboDto>>> GetForCombo();
}
