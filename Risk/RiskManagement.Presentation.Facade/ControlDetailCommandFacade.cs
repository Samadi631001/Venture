using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlDetail;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ControlDetail;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ControlDetailCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IControlDetailCommandFacade
{
    [RequirePermission(Permissions.ControlDetailWrite)]
    public async Task<Result<Guid>> Create(CreateControlDetailDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateControlDetailDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ControlDetailWrite)]
    public async Task<Result<bool>> Edit(EditControlDetailDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditControlDetailDto, Result<bool>>(command);

    [RequirePermission(Permissions.ControlDetailDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteControlDetailDto, Result<bool>>(new DeleteControlDetailDto { Guid = guid, Revision = revision });
}
