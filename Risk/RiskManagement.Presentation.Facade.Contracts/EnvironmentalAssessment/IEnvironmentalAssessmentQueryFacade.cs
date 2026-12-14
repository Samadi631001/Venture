using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessment;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessment;
public interface IEnvironmentalAssessmentQueryFacade
{
    Task<Result<List<EnvironmentalAssessmentListDto>>> List();
    Task<Result<EnvironmentalAssessmentDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalAssessmentComboDto>>> GetForCombo();
}
