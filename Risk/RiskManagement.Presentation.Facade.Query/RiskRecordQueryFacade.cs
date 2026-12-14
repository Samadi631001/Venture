using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskRecord;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskRecord;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskRecordQueryFacade(IQueryBusAsync queryBusAsync) : IRiskRecordQueryFacade
{
    [RequirePermission(Permissions.RiskRecordRead)]
    public Task<Result<List<RiskRecordListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskRecordListDto>>>();

    [RequirePermission(Permissions.RiskRecordRead)]
    public Task<Result<RiskRecordDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskRecordDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskRecordRead)]
    public Task<Result<List<RiskRecordComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskRecordComboDto>>>();

}
