using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessStep;
namespace RiskManagement.Presentation.Facade.Contracts.ProcessStep;
public interface IProcessStepQueryFacade
{
    Task<Result<List<ProcessStepListDto>>> List();
    Task<Result<ProcessStepDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ProcessStepComboDto>>> GetForCombo();
}
