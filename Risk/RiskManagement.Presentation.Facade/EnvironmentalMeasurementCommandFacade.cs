using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalMeasurement;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalMeasurement;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalMeasurementCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalMeasurementCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalMeasurementWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalMeasurementDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalMeasurementDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalMeasurementWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalMeasurementDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalMeasurementDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalMeasurementDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalMeasurementDto, Result<bool>>(new DeleteEnvironmentalMeasurementDto { Guid = guid, Revision = revision });
}
