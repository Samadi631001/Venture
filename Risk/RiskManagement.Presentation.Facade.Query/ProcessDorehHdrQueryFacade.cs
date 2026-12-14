using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessDorehHdr;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ProcessDorehHdr;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class ProcessDorehHdrQueryFacade(IQueryBusAsync queryBusAsync) : IProcessDorehHdrQueryFacade
{
    [RequirePermission(Permissions.ProcessDorehHdrRead)]
    public Task<Result<List<ProcessDorehHdrListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ProcessDorehHdrListDto>>>();

    [RequirePermission(Permissions.ProcessDorehHdrRead)]
    public Task<Result<ProcessDorehHdrDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ProcessDorehHdrDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ProcessDorehHdrRead)]
    public Task<Result<List<ProcessDorehHdrComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ProcessDorehHdrComboDto>>>();

}
