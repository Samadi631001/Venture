using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureRelation;
namespace RiskManagement.Presentation.Facade.Contracts.VentureRelation;
public interface IVentureRelationQueryFacade
{
    Task<Result<List<VentureRelationListDto>>> List();
    Task<Result<VentureRelationDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureRelationComboDto>>> GetForCombo();
}
