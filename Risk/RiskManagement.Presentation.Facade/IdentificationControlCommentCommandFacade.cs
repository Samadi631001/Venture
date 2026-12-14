using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationControlComment;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentificationControlComment;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class IdentificationControlCommentCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IIdentificationControlCommentCommandFacade
{
    [RequirePermission(Permissions.IdentificationControlCommentWrite)]
    public Task<Result<Guid>> Create(CreateIdentificationControlCommentDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateIdentificationControlCommentDto, Result<Guid>>(command);

    [RequirePermission(Permissions.IdentificationControlCommentWrite)]
    public Task<Result<bool>> Edit(EditIdentificationControlCommentDto command) =>
        responsiveCommandBusAsync.Dispatch<EditIdentificationControlCommentDto, Result<bool>>(command);

    [RequirePermission(Permissions.IdentificationControlCommentDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteIdentificationControlCommentDto, Result<bool>>(new DeleteIdentificationControlCommentDto { Guid = guid, Revision = revision });

}
