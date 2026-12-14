using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositiveFactor;
namespace RiskManagement.Presentation.Facade.Contracts.VenturePositiveFactor;
public interface IVenturePositiveFactorQueryFacade
{
    Task<Result<List<VenturePositiveFactorListDto>>> List();
    Task<Result<VenturePositiveFactorDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VenturePositiveFactorComboDto>>> GetForCombo();
}
