using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ControlHeader;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ControlHeaderCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IControlHeaderCommandFacade
{
    [RequirePermission(Permissions.ControlHeaderWrite)]
    public async Task<Result<Guid>> Create(CreateControlHeaderDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateControlHeaderDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ControlHeaderWrite)]
    public async Task<Result<bool>> Edit(EditControlHeaderDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditControlHeaderDto, Result<bool>>(command);

    [RequirePermission(Permissions.ControlHeaderDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteControlHeaderDto, Result<bool>>(new DeleteControlHeaderDto { Guid = guid, Revision = revision });
}
