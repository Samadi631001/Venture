using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImportLayout;
namespace RiskManagement.Presentation.Facade.Contracts.ImportLayout;
public interface IImportLayoutQueryFacade
{
    Task<Result<List<ImportLayoutListDto>>> List();
    Task<Result<ImportLayoutDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ImportLayoutComboDto>>> GetForCombo();
}
