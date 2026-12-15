using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Urgency;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Urgency;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class UrgencyCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IUrgencyCommandFacade
{
    [RequirePermission(Permissions.UrgencyWrite)]
    public async Task<Result<Guid>> Create(CreateUrgencyDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateUrgencyDto, Result<Guid>>(command);

    [RequirePermission(Permissions.UrgencyWrite)]
    public async Task<Result<bool>> Edit(EditUrgencyDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditUrgencyDto, Result<bool>>(command);

    [RequirePermission(Permissions.UrgencyDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteUrgencyDto, Result<bool>>(new DeleteUrgencyDto { Guid = guid, Revision = revision });
}
