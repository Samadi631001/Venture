using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskType;
namespace RiskManagement.Presentation.Facade.Contracts.RiskType;
public interface IRiskTypeQueryFacade
{
    Task<Result<List<RiskTypeListDto>>> List();
    Task<Result<RiskTypeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskTypeComboDto>>> GetForCombo();
}
