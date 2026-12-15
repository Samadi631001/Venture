using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImportField;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ImportField;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ImportFieldQueryFacade(IQueryBusAsync queryBusAsync) : IImportFieldQueryFacade
{
    [RequirePermission(Permissions.ImportFieldRead)]
    public async Task<Result<List<ImportFieldListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ImportFieldListDto>>>();

    [RequirePermission(Permissions.ImportFieldRead)]
    public async Task<Result<ImportFieldDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ImportFieldDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImportFieldRead)]
    public async Task<Result<List<ImportFieldComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ImportFieldComboDto>>>();
}
