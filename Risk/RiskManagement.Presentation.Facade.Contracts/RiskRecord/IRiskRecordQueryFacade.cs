using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskRecord;
namespace RiskManagement.Presentation.Facade.Contracts.RiskRecord;
public interface IRiskRecordQueryFacade
{
    Task<Result<List<RiskRecordListDto>>> List();
    Task<Result<RiskRecordDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskRecordComboDto>>> GetForCombo();
}
