using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessStep;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ProcessStep;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ProcessStepCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IProcessStepCommandFacade
{
    [RequirePermission(Permissions.ProcessStepWrite)]
    public async Task<Result<Guid>> Create(CreateProcessStepDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateProcessStepDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ProcessStepWrite)]
    public async Task<Result<bool>> Edit(EditProcessStepDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditProcessStepDto, Result<bool>>(command);

    [RequirePermission(Permissions.ProcessStepDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteProcessStepDto, Result<bool>>(new DeleteProcessStepDto { Guid = guid, Revision = revision });
}
