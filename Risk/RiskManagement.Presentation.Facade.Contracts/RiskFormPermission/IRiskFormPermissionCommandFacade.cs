using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormPermission;
namespace RiskManagement.Presentation.Facade.Contracts.RiskFormPermission;
public interface IRiskFormPermissionCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskFormPermissionDto command);
    Task<Result<bool>> Edit(EditRiskFormPermissionDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
