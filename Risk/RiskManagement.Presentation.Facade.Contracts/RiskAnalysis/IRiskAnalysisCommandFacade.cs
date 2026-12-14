using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.RiskAnalysis;
public interface IRiskAnalysisCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskAnalysisDto command);
    Task<Result<bool>> Edit(EditRiskAnalysisDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
