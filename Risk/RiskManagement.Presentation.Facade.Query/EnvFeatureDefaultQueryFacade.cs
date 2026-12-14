using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureDefault;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureDefault;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvFeatureDefaultQueryFacade(IQueryBusAsync queryBusAsync) : IEnvFeatureDefaultQueryFacade
{
    [RequirePermission(Permissions.EnvFeatureDefaultRead)]
    public Task<Result<List<EnvFeatureDefaultListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureDefaultListDto>>>();

    [RequirePermission(Permissions.EnvFeatureDefaultRead)]
    public Task<Result<EnvFeatureDefaultDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvFeatureDefaultDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvFeatureDefaultRead)]
    public Task<Result<List<EnvFeatureDefaultComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureDefaultComboDto>>>();

}
