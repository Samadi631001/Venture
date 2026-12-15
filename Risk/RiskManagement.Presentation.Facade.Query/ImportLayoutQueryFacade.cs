using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImportLayout;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ImportLayout;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ImportLayoutQueryFacade(IQueryBusAsync queryBusAsync) : IImportLayoutQueryFacade
{
    [RequirePermission(Permissions.ImportLayoutRead)]
    public async Task<Result<List<ImportLayoutListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ImportLayoutListDto>>>();

    [RequirePermission(Permissions.ImportLayoutRead)]
    public async Task<Result<ImportLayoutDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ImportLayoutDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImportLayoutRead)]
    public async Task<Result<List<ImportLayoutComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ImportLayoutComboDto>>>();
}
