using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessPeriod;
namespace RiskManagement.Presentation.Facade.Contracts.ProcessPeriod;
public interface IProcessPeriodQueryFacade
{
    Task<Result<List<ProcessPeriodListDto>>> List();
    Task<Result<ProcessPeriodDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ProcessPeriodComboDto>>> GetForCombo();
}
