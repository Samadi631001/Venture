using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureRelation;
namespace RiskManagement.Presentation.Facade.Contracts.VentureRelation;
public interface IVentureRelationCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureRelationDto command);
    Task<Result<bool>> Edit(EditVentureRelationDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
