using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAgent;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureAgent;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureAgentCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureAgentCommandFacade
{
    [RequirePermission(Permissions.VentureAgentWrite)]
    public async Task<Result<Guid>> Create(CreateVentureAgentDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureAgentDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureAgentWrite)]
    public async Task<Result<bool>> Edit(EditVentureAgentDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureAgentDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureAgentDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureAgentDto, Result<bool>>(new DeleteVentureAgentDto { Guid = guid, Revision = revision });
}
