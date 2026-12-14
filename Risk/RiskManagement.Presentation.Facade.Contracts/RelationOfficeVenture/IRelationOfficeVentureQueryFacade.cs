using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RelationOfficeVenture;
namespace RiskManagement.Presentation.Facade.Contracts.RelationOfficeVenture;
public interface IRelationOfficeVentureQueryFacade
{
    Task<Result<List<RelationOfficeVentureListDto>>> List();
    Task<Result<RelationOfficeVentureDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RelationOfficeVentureComboDto>>> GetForCombo();
}
