using Epc.Company.Query;
using RiskManagement.Application.Contracts.Compatibility;
namespace RiskManagement.Presentation.Facade.Contracts.Compatibility;
public interface ICompatibilityCommandFacade
{
    Task<Result<Guid>> Create(CreateCompatibilityDto command);
    Task<Result<bool>> Edit(EditCompatibilityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
