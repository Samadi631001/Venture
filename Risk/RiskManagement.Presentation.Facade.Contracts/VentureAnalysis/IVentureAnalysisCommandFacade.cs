using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.VentureAnalysis;
public interface IVentureAnalysisCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureAnalysisDto command);
    Task<Result<bool>> Edit(EditVentureAnalysisDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
