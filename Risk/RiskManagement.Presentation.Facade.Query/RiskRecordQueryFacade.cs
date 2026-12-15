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
    public async Task<Result<List<RiskRecordListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskRecordListDto>>>();

    [RequirePermission(Permissions.RiskRecordRead)]
    public async Task<Result<RiskRecordDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskRecordDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskRecordRead)]
    public async Task<Result<List<RiskRecordComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskRecordComboDto>>>();
}
