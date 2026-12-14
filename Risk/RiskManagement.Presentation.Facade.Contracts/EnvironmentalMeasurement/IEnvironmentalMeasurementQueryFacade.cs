using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalMeasurement;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalMeasurement;
public interface IEnvironmentalMeasurementQueryFacade
{
    Task<Result<List<EnvironmentalMeasurementListDto>>> List();
    Task<Result<EnvironmentalMeasurementDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalMeasurementComboDto>>> GetForCombo();
}
