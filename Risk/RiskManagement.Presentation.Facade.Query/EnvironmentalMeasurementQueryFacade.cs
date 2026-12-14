using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalMeasurement;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalMeasurement;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvironmentalMeasurementQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalMeasurementQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
    public Task<Result<List<EnvironmentalMeasurementListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalMeasurementListDto>>>();

    [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
    public Task<Result<EnvironmentalMeasurementDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvironmentalMeasurementDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
    public Task<Result<List<EnvironmentalMeasurementComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalMeasurementComboDto>>>();

}
