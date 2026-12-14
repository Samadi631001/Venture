using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsHeader;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsHeader;
public interface IJobHazardsHeaderCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardsHeaderDto command);
    Task<Result<bool>> Edit(EditJobHazardsHeaderDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
