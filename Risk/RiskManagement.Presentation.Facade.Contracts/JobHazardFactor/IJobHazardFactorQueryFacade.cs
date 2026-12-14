using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardFactor;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardFactor;
public interface IJobHazardFactorQueryFacade
{
    Task<Result<List<JobHazardFactorListDto>>> List();
    Task<Result<JobHazardFactorDetailDto>> GetDetails(Guid guid);
    Task<Result<List<JobHazardFactorComboDto>>> GetForCombo();
}
