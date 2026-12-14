using Epc.Company.Query;
using RiskManagement.Application.Contracts.FormDefinition;
namespace RiskManagement.Presentation.Facade.Contracts.FormDefinition;
public interface IFormDefinitionCommandFacade
{
    Task<Result<Guid>> Create(CreateFormDefinitionDto command);
    Task<Result<bool>> Edit(EditFormDefinitionDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
