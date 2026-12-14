using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.HazardType;
namespace RiskManagement.Presentation.Facade.Contracts.HazardType;
public interface IHazardTypeQueryFacade
{
    Task<Result<List<HazardTypeListDto>>> List();
    Task<Result<HazardTypeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<HazardTypeComboDto>>> GetForCombo();
}
