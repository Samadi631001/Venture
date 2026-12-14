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
    public Task<Result<Guid>> Create(CreateEnvironmentalMeasurementDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalMeasurementDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalMeasurementWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalMeasurementDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalMeasurementDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalMeasurementDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalMeasurementDto, Result<bool>>(new DeleteEnvironmentalMeasurementDto { Guid = guid, Revision = revision });

}
