using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.InternalRiskType;
namespace RiskManagement.Presentation.Facade.Contracts.InternalRiskType;
public interface IInternalRiskTypeQueryFacade
{
    Task<Result<List<InternalRiskTypeListDto>>> List();
    Task<Result<InternalRiskTypeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<InternalRiskTypeComboDto>>> GetForCombo();
}
