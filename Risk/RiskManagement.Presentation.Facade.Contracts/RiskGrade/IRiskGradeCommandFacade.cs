using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskGrade;
namespace RiskManagement.Presentation.Facade.Contracts.RiskGrade;
public interface IRiskGradeCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskGradeDto command);
    Task<Result<bool>> Edit(EditRiskGradeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
