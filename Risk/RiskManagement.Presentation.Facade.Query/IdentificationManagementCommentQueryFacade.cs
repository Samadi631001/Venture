using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationManagementComment;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentificationManagementComment;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class IdentificationManagementCommentQueryFacade(IQueryBusAsync queryBusAsync) : IIdentificationManagementCommentQueryFacade
{
    [RequirePermission(Permissions.IdentificationManagementCommentRead)]
    public Task<Result<List<IdentificationManagementCommentListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<IdentificationManagementCommentListDto>>>();

    [RequirePermission(Permissions.IdentificationManagementCommentRead)]
    public Task<Result<IdentificationManagementCommentDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<IdentificationManagementCommentDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.IdentificationManagementCommentRead)]
    public Task<Result<List<IdentificationManagementCommentComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<IdentificationManagementCommentComboDto>>>();

}
