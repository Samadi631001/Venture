using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsPeriod;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsPeriod;
public interface IJobHazardsPeriodQueryFacade
{
    Task<Result<List<JobHazardsPeriodListDto>>> List();
    Task<Result<JobHazardsPeriodDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardsPeriodComboDto>>> GetForCombo();
}
