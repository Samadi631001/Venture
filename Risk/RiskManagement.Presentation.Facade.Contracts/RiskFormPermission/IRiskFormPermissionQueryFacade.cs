using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormPermission;
namespace RiskManagement.Presentation.Facade.Contracts.RiskFormPermission;
public interface IRiskFormPermissionQueryFacade
{
    Task<Result<List<RiskFormPermissionListDto>>> List();
    Task<Result<RiskFormPermissionDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskFormPermissionComboDto>>> GetForCombo();
}
