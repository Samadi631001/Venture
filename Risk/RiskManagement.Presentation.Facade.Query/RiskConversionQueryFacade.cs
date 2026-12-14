using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskConversion;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskConversion;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskConversionQueryFacade(IQueryBusAsync queryBusAsync) : IRiskConversionQueryFacade
{
    [RequirePermission(Permissions.RiskConversionRead)]
    public Task<Result<List<RiskConversionListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskConversionListDto>>>();

    [RequirePermission(Permissions.RiskConversionRead)]
    public Task<Result<RiskConversionDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskConversionDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskConversionRead)]
    public Task<Result<List<RiskConversionComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskConversionComboDto>>>();

}
