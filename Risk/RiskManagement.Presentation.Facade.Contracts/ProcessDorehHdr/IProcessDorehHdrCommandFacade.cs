using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessDorehHdr;
namespace RiskManagement.Presentation.Facade.Contracts.ProcessDorehHdr;
public interface IProcessDorehHdrCommandFacade
{
    Task<Result<Guid>> Create(CreateProcessDorehHdrDto command);
    Task<Result<bool>> Edit(EditProcessDorehHdrDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
