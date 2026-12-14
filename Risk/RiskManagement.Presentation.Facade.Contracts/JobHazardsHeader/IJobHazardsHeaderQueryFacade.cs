using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsHeader;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsHeader;
public interface IJobHazardsHeaderQueryFacade
{
    Task<Result<List<JobHazardsHeaderListDto>>> List();
    Task<Result<JobHazardsHeaderDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardsHeaderComboDto>>> GetForCombo();
}
