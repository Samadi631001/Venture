using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationOfficeVenture;
namespace RiskManagement.Presentation.Facade.Contracts.RelationOfficeVenture;
public interface IRelationOfficeVentureCommandFacade
{
    Task<Result<Guid>> Create(CreateRelationOfficeVentureDto command);
    Task<Result<bool>> Edit(EditRelationOfficeVentureDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
