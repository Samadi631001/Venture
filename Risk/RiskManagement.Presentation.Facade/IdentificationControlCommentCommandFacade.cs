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
    public async Task<Result<Guid>> Create(CreateIdentificationControlCommentDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateIdentificationControlCommentDto, Result<Guid>>(command);

    [RequirePermission(Permissions.IdentificationControlCommentWrite)]
    public async Task<Result<bool>> Edit(EditIdentificationControlCommentDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditIdentificationControlCommentDto, Result<bool>>(command);

    [RequirePermission(Permissions.IdentificationControlCommentDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteIdentificationControlCommentDto, Result<bool>>(new DeleteIdentificationControlCommentDto { Guid = guid, Revision = revision });
}
