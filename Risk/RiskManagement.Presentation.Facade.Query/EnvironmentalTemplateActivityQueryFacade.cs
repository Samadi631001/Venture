using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateActivity;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class EnvironmentalTemplateActivityQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalTemplateActivityQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
    public async Task<Result<List<EnvironmentalTemplateActivityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateActivityListDto>>>();

    [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
    public async Task<Result<EnvironmentalTemplateActivityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalTemplateActivityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
    public async Task<Result<List<EnvironmentalTemplateActivityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateActivityComboDto>>>();
}
