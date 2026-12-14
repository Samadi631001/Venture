using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureMerge;
namespace RiskManagement.Presentation.Facade.Contracts.VentureMerge;
public interface IVentureMergeQueryFacade
{
    Task<Result<List<VentureMergeListDto>>> List();
    Task<Result<VentureMergeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureMergeComboDto>>> GetForCombo();
}
