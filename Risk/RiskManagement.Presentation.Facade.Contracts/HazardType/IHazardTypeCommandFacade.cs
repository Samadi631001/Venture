using Epc.Company.Query;
using RiskManagement.Application.Contracts.HazardType;
namespace RiskManagement.Presentation.Facade.Contracts.HazardType;
public interface IHazardTypeCommandFacade
{
    Task<Result<Guid>> Create(CreateHazardTypeDto command);
    Task<Result<bool>> Edit(EditHazardTypeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
