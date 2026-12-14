using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsHdr;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsHdr;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvFeatureAndEffectsHdrQueryFacade(IQueryBusAsync queryBusAsync) : IEnvFeatureAndEffectsHdrQueryFacade
{
    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrRead)]
    public Task<Result<List<EnvFeatureAndEffectsHdrListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureAndEffectsHdrListDto>>>();

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrRead)]
    public Task<Result<EnvFeatureAndEffectsHdrDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvFeatureAndEffectsHdrDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrRead)]
    public Task<Result<List<EnvFeatureAndEffectsHdrComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureAndEffectsHdrComboDto>>>();

}
