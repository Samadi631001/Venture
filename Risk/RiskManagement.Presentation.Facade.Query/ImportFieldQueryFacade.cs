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
    public Task<Result<List<ImportFieldListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ImportFieldListDto>>>();

    [RequirePermission(Permissions.ImportFieldRead)]
    public Task<Result<ImportFieldDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ImportFieldDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImportFieldRead)]
    public Task<Result<List<ImportFieldComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ImportFieldComboDto>>>();

}
