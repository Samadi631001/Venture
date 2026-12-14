using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.HdrStructure;
namespace RiskManagement.Presentation.Facade.Contracts.HdrStructure;
public interface IHdrStructureQueryFacade
{
    Task<Result<List<HdrStructureListDto>>> List();
    Task<Result<HdrStructureDetailDto>> GetDetails(Guid guid);
    Task<Result<List<HdrStructureComboDto>>> GetForCombo();
}
