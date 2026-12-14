using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComControl;
namespace RiskManagement.Presentation.Facade.Contracts.IdentityComControl;
public interface IIdentityComControlCommandFacade
{
    Task<Result<Guid>> Create(CreateIdentityComControlDto command);
    Task<Result<bool>> Edit(EditIdentityComControlDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
