using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationManagementComment;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentificationManagementComment;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class IdentificationManagementCommentCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IIdentificationManagementCommentCommandFacade
{
    [RequirePermission(Permissions.IdentificationManagementCommentWrite)]
    public async Task<Result<Guid>> Create(CreateIdentificationManagementCommentDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateIdentificationManagementCommentDto, Result<Guid>>(command);

    [RequirePermission(Permissions.IdentificationManagementCommentWrite)]
    public async Task<Result<bool>> Edit(EditIdentificationManagementCommentDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditIdentificationManagementCommentDto, Result<bool>>(command);

    [RequirePermission(Permissions.IdentificationManagementCommentDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteIdentificationManagementCommentDto, Result<bool>>(new DeleteIdentificationManagementCommentDto { Guid = guid, Revision = revision });
}
