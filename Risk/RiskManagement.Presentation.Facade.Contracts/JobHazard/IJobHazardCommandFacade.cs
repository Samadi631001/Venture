using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazard;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazard;
public interface IJobHazardCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardDto command);
    Task<Result<bool>> Edit(EditJobHazardDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
