using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateFeature;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateFeature;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvTemplateFeatureQueryFacade(IQueryBusAsync queryBusAsync) : IEnvTemplateFeatureQueryFacade
{
    [RequirePermission(Permissions.EnvTemplateFeatureRead)]
    public Task<Result<List<EnvTemplateFeatureListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvTemplateFeatureListDto>>>();

    [RequirePermission(Permissions.EnvTemplateFeatureRead)]
    public Task<Result<EnvTemplateFeatureDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvTemplateFeatureDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvTemplateFeatureRead)]
    public Task<Result<List<EnvTemplateFeatureComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvTemplateFeatureComboDto>>>();

}
