using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityHeader;
namespace RiskManagement.Presentation.Facade.Contracts.IdentityHeader;
public interface IIdentityHeaderCommandFacade
{
    Task<Result<Guid>> Create(CreateIdentityHeaderDto command);
    Task<Result<bool>> Edit(EditIdentityHeaderDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
