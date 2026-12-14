using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAgent;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsAgent;
public interface IJobHazardsAgentQueryFacade
{
    Task<Result<List<JobHazardsAgentListDto>>> List();
    Task<Result<JobHazardsAgentDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardsAgentComboDto>>> GetForCombo();
}
