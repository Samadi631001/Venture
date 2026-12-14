using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAssessmentForm;
namespace RiskManagement.Presentation.Facade.Contracts.RiskAssessmentForm;
public interface IRiskAssessmentFormCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskAssessmentFormDto command);
    Task<Result<bool>> Edit(EditRiskAssessmentFormDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
