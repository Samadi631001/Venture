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
    public async Task<Result<List<EnvironmentalEffectLinkListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalEffectLinkListDto>>>();

    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    public async Task<Result<EnvironmentalEffectLinkDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalEffectLinkDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    public async Task<Result<List<EnvironmentalEffectLinkComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalEffectLinkComboDto>>>();
}
