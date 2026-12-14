using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositiveFactor;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VenturePositiveFactor;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VenturePositiveFactorCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVenturePositiveFactorCommandFacade
{
    [RequirePermission(Permissions.VenturePositiveFactorWrite)]
    public Task<Result<Guid>> Create(CreateVenturePositiveFactorDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVenturePositiveFactorDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VenturePositiveFactorWrite)]
    public Task<Result<bool>> Edit(EditVenturePositiveFactorDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVenturePositiveFactorDto, Result<bool>>(command);

    [RequirePermission(Permissions.VenturePositiveFactorDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVenturePositiveFactorDto, Result<bool>>(new DeleteVenturePositiveFactorDto { Guid = guid, Revision = revision });

}
