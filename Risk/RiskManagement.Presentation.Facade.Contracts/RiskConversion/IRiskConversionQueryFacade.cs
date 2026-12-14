using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskConversion;
namespace RiskManagement.Presentation.Facade.Contracts.RiskConversion;
public interface IRiskConversionQueryFacade
{
    Task<Result<List<RiskConversionListDto>>> List();
    Task<Result<RiskConversionDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskConversionComboDto>>> GetForCombo();
}
