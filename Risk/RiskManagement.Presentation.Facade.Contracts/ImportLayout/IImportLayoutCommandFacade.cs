using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportLayout;
namespace RiskManagement.Presentation.Facade.Contracts.ImportLayout;
public interface IImportLayoutCommandFacade
{
    Task<Result<Guid>> Create(CreateImportLayoutDto command);
    Task<Result<bool>> Edit(EditImportLayoutDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
