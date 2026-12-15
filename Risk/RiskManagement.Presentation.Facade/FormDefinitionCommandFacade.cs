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
    public async Task<Result<Guid>> Create(CreateFormDefinitionDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateFormDefinitionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.FormDefinitionWrite)]
    public async Task<Result<bool>> Edit(EditFormDefinitionDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditFormDefinitionDto, Result<bool>>(command);

    [RequirePermission(Permissions.FormDefinitionDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteFormDefinitionDto, Result<bool>>(new DeleteFormDefinitionDto { Guid = guid, Revision = revision });
}
