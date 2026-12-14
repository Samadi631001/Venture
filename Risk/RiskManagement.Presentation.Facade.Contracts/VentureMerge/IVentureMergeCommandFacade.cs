using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureMerge;
namespace RiskManagement.Presentation.Facade.Contracts.VentureMerge;
public interface IVentureMergeCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureMergeDto command);
    Task<Result<bool>> Edit(EditVentureMergeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
