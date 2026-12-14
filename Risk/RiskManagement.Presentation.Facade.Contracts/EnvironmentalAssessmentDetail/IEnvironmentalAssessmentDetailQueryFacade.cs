using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessmentDetail;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessmentDetail;
public interface IEnvironmentalAssessmentDetailQueryFacade
{
    Task<Result<List<EnvironmentalAssessmentDetailListDto>>> List();
    Task<Result<EnvironmentalAssessmentDetailDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalAssessmentDetailComboDto>>> GetForCombo();
}
