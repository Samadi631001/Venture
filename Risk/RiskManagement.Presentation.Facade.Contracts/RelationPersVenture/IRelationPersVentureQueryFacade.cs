using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RelationPersVenture;
namespace RiskManagement.Presentation.Facade.Contracts.RelationPersVenture;
public interface IRelationPersVentureQueryFacade
{
    Task<Result<List<RelationPersVentureListDto>>> List();
    Task<Result<RelationPersVentureDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RelationPersVentureComboDto>>> GetForCombo();
}
