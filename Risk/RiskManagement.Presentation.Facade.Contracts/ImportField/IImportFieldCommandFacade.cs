using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportField;
namespace RiskManagement.Presentation.Facade.Contracts.ImportField;
public interface IImportFieldCommandFacade
{
    Task<Result<Guid>> Create(CreateImportFieldDto command);
    Task<Result<bool>> Edit(EditImportFieldDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
