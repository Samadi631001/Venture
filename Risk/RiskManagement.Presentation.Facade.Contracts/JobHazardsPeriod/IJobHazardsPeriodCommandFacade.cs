using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsPeriod;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsPeriod;
public interface IJobHazardsPeriodCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardsPeriodDto command);
    Task<Result<bool>> Edit(EditJobHazardsPeriodDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
