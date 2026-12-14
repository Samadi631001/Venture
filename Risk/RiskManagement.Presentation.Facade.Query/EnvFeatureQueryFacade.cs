using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeature;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeature;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvFeatureQueryFacade(IQueryBusAsync queryBusAsync) : IEnvFeatureQueryFacade
{
    [RequirePermission(Permissions.EnvFeatureRead)]
    public Task<Result<List<EnvFeatureListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureListDto>>>();

    [RequirePermission(Permissions.EnvFeatureRead)]
    public Task<Result<EnvFeatureDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvFeatureDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvFeatureRead)]
    public Task<Result<List<EnvFeatureComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureComboDto>>>();

}
