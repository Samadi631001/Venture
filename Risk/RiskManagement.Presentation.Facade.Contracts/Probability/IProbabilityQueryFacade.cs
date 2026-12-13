using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Probability;
namespace RiskManagement.Presentation.Facade.Contracts.Probability;
public interface IProbabilityQueryFacade
{
    Task<Result<List<ProbabilityListDto>>> List();
    Task<Result<ProbabilityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ProbabilityComboDto>>> GetForCombo();
}
