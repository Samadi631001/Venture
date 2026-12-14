using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationPersVenture;
namespace RiskManagement.Presentation.Facade.Contracts.RelationPersVenture;
public interface IRelationPersVentureCommandFacade
{
    Task<Result<Guid>> Create(CreateRelationPersVentureDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
