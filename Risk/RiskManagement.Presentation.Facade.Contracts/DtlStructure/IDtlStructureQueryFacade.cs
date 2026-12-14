using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DtlStructure;
namespace RiskManagement.Presentation.Facade.Contracts.DtlStructure;
public interface IDtlStructureQueryFacade
{
    Task<Result<List<DtlStructureListDto>>> List();
    Task<Result<DtlStructureDetailDto>> GetDetails(Guid guid);
    Task<Result<List<DtlStructureComboDto>>> GetForCombo();
}
