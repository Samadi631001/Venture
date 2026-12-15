using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateUnit;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class EnvironmentalTemplateUnitQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalTemplateUnitQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
    public async Task<Result<List<EnvironmentalTemplateUnitListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateUnitListDto>>>();

    [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
    public async Task<Result<EnvironmentalTemplateUnitDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalTemplateUnitDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
    public async Task<Result<List<EnvironmentalTemplateUnitComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateUnitComboDto>>>();
}
