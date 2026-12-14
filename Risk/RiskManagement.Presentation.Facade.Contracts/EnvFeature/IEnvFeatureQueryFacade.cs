using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeature;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeature;
public interface IEnvFeatureQueryFacade
{
    Task<Result<List<EnvFeatureListDto>>> List();
    Task<Result<EnvFeatureDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvFeatureComboDto>>> GetForCombo();
}
