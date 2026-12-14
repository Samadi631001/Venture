using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvActivity;
public interface IEnvActivityQueryFacade
{
    Task<Result<List<EnvActivityListDto>>> List();
    Task<Result<EnvActivityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvActivityComboDto>>> GetForCombo();
}
