using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskTypeInside;
namespace RiskManagement.Presentation.Facade.Contracts.RiskTypeInside;
public interface IRiskTypeInsideQueryFacade
{
    Task<Result<List<RiskTypeInsideListDto>>> List();
    Task<Result<RiskTypeInsideDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskTypeInsideComboDto>>> GetForCombo();
}
