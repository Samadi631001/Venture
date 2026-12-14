using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardPeriod;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardPeriod;
public interface IJobHazardPeriodCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardPeriodDto command);
    Task<Result<bool>> Edit(EditJobHazardPeriodDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
