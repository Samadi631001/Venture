using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateFeature;
namespace RiskManagement.Presentation.Facade.Contracts.EnvTemplateFeature;
public interface IEnvTemplateFeatureQueryFacade
{
    Task<Result<List<EnvTemplateFeatureListDto>>> List();
    Task<Result<EnvTemplateFeatureDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvTemplateFeatureComboDto>>> GetForCombo();
}
