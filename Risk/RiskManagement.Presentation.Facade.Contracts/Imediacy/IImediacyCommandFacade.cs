using Epc.Company.Query;
using RiskManagement.Application.Contracts.Imediacy;
namespace RiskManagement.Presentation.Facade.Contracts.Imediacy;
public interface IImediacyCommandFacade
{
    Task<Result<Guid>> Create(CreateImediacyDto command);
    Task<Result<bool>> Edit(EditImediacyDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
