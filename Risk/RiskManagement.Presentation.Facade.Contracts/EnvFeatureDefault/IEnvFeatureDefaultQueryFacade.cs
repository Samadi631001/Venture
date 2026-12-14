using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureDefault;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeatureDefault;
public interface IEnvFeatureDefaultQueryFacade
{
    Task<Result<List<EnvFeatureDefaultListDto>>> List();
    Task<Result<EnvFeatureDefaultDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvFeatureDefaultComboDto>>> GetForCombo();
}
