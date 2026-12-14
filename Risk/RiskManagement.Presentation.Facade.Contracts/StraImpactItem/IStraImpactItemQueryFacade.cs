using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.StraImpactItem;
namespace RiskManagement.Presentation.Facade.Contracts.StraImpactItem;
public interface IStraImpactItemQueryFacade
{
    Task<Result<List<StraImpactItemListDto>>> List();
    Task<Result<StraImpactItemDetailDto>> GetDetails(Guid guid);
    Task<Result<List<StraImpactItemComboDto>>> GetForCombo();
}
