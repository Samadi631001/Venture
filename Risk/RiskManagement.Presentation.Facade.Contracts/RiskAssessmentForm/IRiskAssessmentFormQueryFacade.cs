using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;
namespace RiskManagement.Presentation.Facade.Contracts.RiskAssessmentForm;
public interface IRiskAssessmentFormQueryFacade
{
    Task<Result<List<RiskAssessmentFormListDto>>> List();
    Task<Result<RiskAssessmentFormDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskAssessmentFormComboDto>>> GetForCombo();
}
