using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImportField;
namespace RiskManagement.Presentation.Facade.Contracts.ImportField;
public interface IImportFieldQueryFacade
{
    Task<Result<List<ImportFieldListDto>>> List();
    Task<Result<ImportFieldDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ImportFieldComboDto>>> GetForCombo();
}
