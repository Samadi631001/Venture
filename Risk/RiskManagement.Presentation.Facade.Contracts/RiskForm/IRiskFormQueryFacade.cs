using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskForm;
namespace RiskManagement.Presentation.Facade.Contracts.RiskForm;
public interface IRiskFormQueryFacade
{
    Task<Result<List<RiskFormListDto>>> List();
    Task<Result<RiskFormDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskFormComboDto>>> GetForCombo();
}
