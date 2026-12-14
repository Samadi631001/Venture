using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Imediacy;
namespace RiskManagement.Presentation.Facade.Contracts.Imediacy;
public interface IImediacyQueryFacade
{
    Task<Result<List<ImediacyListDto>>> List();
    Task<Result<ImediacyDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ImediacyComboDto>>> GetForCombo();
}
