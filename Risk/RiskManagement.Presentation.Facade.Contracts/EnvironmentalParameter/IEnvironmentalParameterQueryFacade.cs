using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalParameter;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalParameter;
public interface IEnvironmentalParameterQueryFacade
{
    Task<Result<List<EnvironmentalParameterListDto>>> List();
    Task<Result<EnvironmentalParameterDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalParameterComboDto>>> GetForCombo();
}
