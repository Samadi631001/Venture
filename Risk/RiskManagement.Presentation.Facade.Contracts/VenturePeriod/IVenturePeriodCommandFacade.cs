using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePeriod;
namespace RiskManagement.Presentation.Facade.Contracts.VenturePeriod;
public interface IVenturePeriodCommandFacade
{
    Task<Result<Guid>> Create(CreateVenturePeriodDto command);
    Task<Result<bool>> Edit(EditVenturePeriodDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
