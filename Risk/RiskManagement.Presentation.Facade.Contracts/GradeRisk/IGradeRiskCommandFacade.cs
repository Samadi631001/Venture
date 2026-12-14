using Epc.Company.Query;
using RiskManagement.Application.Contracts.GradeRisk;
namespace RiskManagement.Presentation.Facade.Contracts.GradeRisk;
public interface IGradeRiskCommandFacade
{
    Task<Result<Guid>> Create(CreateGradeRiskDto command);
    Task<Result<bool>> Edit(EditGradeRiskDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
