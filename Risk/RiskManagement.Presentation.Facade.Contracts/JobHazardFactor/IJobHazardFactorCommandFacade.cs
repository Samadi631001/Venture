using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardFactor;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardFactor;
public interface IJobHazardFactorCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardFactorDto command);
    Task<Result<bool>> Edit(EditJobHazardFactorDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
