using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Duration;
namespace RiskManagement.Presentation.Facade.Contracts.Duration;
public interface IDurationQueryFacade
{
    Task<Result<List<DurationListDto>>> List();
    Task<Result<DurationDetailDto>> GetDetails(Guid guid);
    Task<Result<List<DurationComboDto>>> GetForCombo();
}
