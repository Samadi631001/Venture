using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class EnvironmentalTemplateAspectQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalTemplateAspectQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    public async Task<Result<List<EnvironmentalTemplateAspectListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateAspectListDto>>>();

    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    public async Task<Result<EnvironmentalTemplateAspectDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalTemplateAspectDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    public async Task<Result<List<EnvironmentalTemplateAspectComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateAspectComboDto>>>();
}
