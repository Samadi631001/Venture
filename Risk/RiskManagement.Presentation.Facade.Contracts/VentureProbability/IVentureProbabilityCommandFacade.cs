using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureProbability;
namespace RiskManagement.Presentation.Facade.Contracts.VentureProbability;
public interface IVentureProbabilityCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureProbabilityDto command);
    Task<Result<bool>> Edit(EditVentureProbabilityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
