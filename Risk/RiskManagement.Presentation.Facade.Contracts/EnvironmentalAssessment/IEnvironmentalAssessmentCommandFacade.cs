using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessment;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessment;
public interface IEnvironmentalAssessmentCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalAssessmentDto command);
    Task<Result<bool>> Edit(EditEnvironmentalAssessmentDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
