using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.FormDefinition;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.FormDefinition;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class FormDefinitionCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IFormDefinitionCommandFacade
{
    [RequirePermission(Permissions.FormDefinitionWrite)]
    public Task<Result<Guid>> Create(CreateFormDefinitionDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateFormDefinitionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.FormDefinitionWrite)]
    public Task<Result<bool>> Edit(EditFormDefinitionDto command) =>
        responsiveCommandBusAsync.Dispatch<EditFormDefinitionDto, Result<bool>>(command);

    [RequirePermission(Permissions.FormDefinitionDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteFormDefinitionDto, Result<bool>>(new DeleteFormDefinitionDto { Guid = guid, Revision = revision });

}
