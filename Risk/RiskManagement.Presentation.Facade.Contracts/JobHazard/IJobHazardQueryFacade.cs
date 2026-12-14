using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazard;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazard;
public interface IJobHazardQueryFacade
{
    Task<Result<List<JobHazardListDto>>> List();
    Task<Result<JobHazardDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardComboDto>>> GetForCombo();
}
