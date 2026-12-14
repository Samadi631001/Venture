using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffectLink;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffectLink;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvironmentalEffectLinkQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalEffectLinkQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    public Task<Result<List<EnvironmentalEffectLinkListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalEffectLinkListDto>>>();

    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    public Task<Result<EnvironmentalEffectLinkDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvironmentalEffectLinkDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    public Task<Result<List<EnvironmentalEffectLinkComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalEffectLinkComboDto>>>();

}
