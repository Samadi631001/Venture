using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardAnalysis;
public interface IJobHazardAnalysisQueryFacade
{
    Task<Result<List<JobHazardAnalysisListDto>>> List();
    Task<Result<JobHazardAnalysisDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardAnalysisComboDto>>> GetForCombo();
}
