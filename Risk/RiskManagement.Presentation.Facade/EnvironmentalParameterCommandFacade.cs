using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalParameter;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalParameter;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalParameterCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalParameterCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalParameterWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalParameterDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalParameterDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalParameterWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalParameterDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalParameterDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalParameterDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalParameterDto, Result<bool>>(new DeleteEnvironmentalParameterDto { Guid = guid, Revision = revision });
}
