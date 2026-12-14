using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComManage;
namespace RiskManagement.Presentation.Facade.Contracts.IdentityComManage;
public interface IIdentityComManageQueryFacade
{
    Task<Result<List<IdentityComManageListDto>>> List();
    Task<Result<IdentityComManageDetailDto>> GetDetails(Guid guid);
    Task<Result<List<IdentityComManageComboDto>>> GetForCombo();
}
