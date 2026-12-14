using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComManage;
namespace RiskManagement.Presentation.Facade.Contracts.IdentityComManage;
public interface IIdentityComManageCommandFacade
{
    Task<Result<Guid>> Create(CreateIdentityComManageDto command);
    Task<Result<bool>> Edit(EditIdentityComManageDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
