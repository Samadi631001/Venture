using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspectDefault;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspectDefault;
public interface IEnvironmentalAspectDefaultQueryFacade
{
    Task<Result<List<EnvironmentalAspectDefaultListDto>>> List();
    Task<Result<EnvironmentalAspectDefaultDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalAspectDefaultComboDto>>> GetForCombo();
}
