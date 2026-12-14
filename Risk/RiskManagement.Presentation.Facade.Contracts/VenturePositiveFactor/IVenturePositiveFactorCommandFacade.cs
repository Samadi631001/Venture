using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositiveFactor;
namespace RiskManagement.Presentation.Facade.Contracts.VenturePositiveFactor;
public interface IVenturePositiveFactorCommandFacade
{
    Task<Result<Guid>> Create(CreateVenturePositiveFactorDto command);
    Task<Result<bool>> Edit(EditVenturePositiveFactorDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
