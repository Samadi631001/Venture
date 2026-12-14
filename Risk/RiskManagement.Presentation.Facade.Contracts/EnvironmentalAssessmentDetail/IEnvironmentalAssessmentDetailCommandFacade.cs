using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessmentDetail;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessmentDetail;
public interface IEnvironmentalAssessmentDetailCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalAssessmentDetailDto command);
    Task<Result<bool>> Edit(EditEnvironmentalAssessmentDetailDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
