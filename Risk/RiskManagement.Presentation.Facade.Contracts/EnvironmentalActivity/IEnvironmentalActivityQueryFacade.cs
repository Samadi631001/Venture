using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalActivity;
public interface IEnvironmentalActivityQueryFacade
{
    Task<Result<List<EnvironmentalActivityListDto>>> List();
    Task<Result<EnvironmentalActivityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalActivityComboDto>>> GetForCombo();
}
