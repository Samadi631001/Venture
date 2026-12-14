using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsAnalysis;
public interface IJobHazardsAnalysisQueryFacade
{
    Task<Result<List<JobHazardsAnalysisListDto>>> List();
    Task<Result<JobHazardsAnalysisDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardsAnalysisComboDto>>> GetForCombo();
}
