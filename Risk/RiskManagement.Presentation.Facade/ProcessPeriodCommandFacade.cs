using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessPeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ProcessPeriod;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ProcessPeriodCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IProcessPeriodCommandFacade
{
    [RequirePermission(Permissions.ProcessPeriodWrite)]
    public async Task<Result<Guid>> Create(CreateProcessPeriodDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateProcessPeriodDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ProcessPeriodWrite)]
    public async Task<Result<bool>> Edit(EditProcessPeriodDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditProcessPeriodDto, Result<bool>>(command);

    [RequirePermission(Permissions.ProcessPeriodDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteProcessPeriodDto, Result<bool>>(new DeleteProcessPeriodDto { Guid = guid, Revision = revision });
}
