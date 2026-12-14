using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Complexity;
namespace RiskManagement.Presentation.Facade.Contracts.Complexity;
public interface IComplexityQueryFacade
{
    Task<Result<List<ComplexityListDto>>> List();
    Task<Result<ComplexityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ComplexityComboDto>>> GetForCombo();
}
