using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalActivity;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalActivityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalActivityCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalActivityWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalActivityDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalActivityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalActivityWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalActivityDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalActivityDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalActivityDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalActivityDto, Result<bool>>(new DeleteEnvironmentalActivityDto { Guid = guid, Revision = revision });
}
