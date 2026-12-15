using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositiveFactor;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VenturePositiveFactor;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VenturePositiveFactorQueryFacade(IQueryBusAsync queryBusAsync) : IVenturePositiveFactorQueryFacade
{
    [RequirePermission(Permissions.VenturePositiveFactorRead)]
    public async Task<Result<List<VenturePositiveFactorListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VenturePositiveFactorListDto>>>();

    [RequirePermission(Permissions.VenturePositiveFactorRead)]
    public async Task<Result<VenturePositiveFactorDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VenturePositiveFactorDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VenturePositiveFactorRead)]
    public async Task<Result<List<VenturePositiveFactorComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VenturePositiveFactorComboDto>>>();
}
