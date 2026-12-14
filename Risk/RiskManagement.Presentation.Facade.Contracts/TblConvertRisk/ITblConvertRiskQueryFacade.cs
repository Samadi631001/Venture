using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.TblConvertRisk;
namespace RiskManagement.Presentation.Facade.Contracts.TblConvertRisk;
public interface ITblConvertRiskQueryFacade
{
    Task<Result<List<TblConvertRiskListDto>>> List();
    Task<Result<TblConvertRiskDetailDto>> GetDetails(Guid guid);
    Task<Result<List<TblConvertRiskComboDto>>> GetForCombo();
}
