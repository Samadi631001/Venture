using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardPeriod;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardPeriod;
public interface IJobHazardPeriodQueryFacade
{
    Task<Result<List<JobHazardPeriodListDto>>> List();
    Task<Result<JobHazardPeriodDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardPeriodComboDto>>> GetForCombo();
}
