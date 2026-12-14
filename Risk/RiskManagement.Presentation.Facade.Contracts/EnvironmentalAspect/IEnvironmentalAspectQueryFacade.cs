using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspect;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspect;
public interface IEnvironmentalAspectQueryFacade
{
    Task<Result<List<EnvironmentalAspectListDto>>> List();
    Task<Result<EnvironmentalAspectDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalAspectComboDto>>> GetForCombo();
}
