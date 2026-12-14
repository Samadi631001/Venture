using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Intensity;
namespace RiskManagement.Presentation.Facade.Contracts.Intensity;
public interface IIntensityQueryFacade
{
    Task<Result<List<IntensityListDto>>> List();
    Task<Result<IntensityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<IntensityComboDto>>> GetForCombo();
}
