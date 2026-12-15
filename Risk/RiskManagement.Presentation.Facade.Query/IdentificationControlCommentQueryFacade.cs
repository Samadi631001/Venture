using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationControlComment;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentificationControlComment;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class IdentificationControlCommentQueryFacade(IQueryBusAsync queryBusAsync) : IIdentificationControlCommentQueryFacade
{
    [RequirePermission(Permissions.IdentificationControlCommentRead)]
    public async Task<Result<List<IdentificationControlCommentListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<IdentificationControlCommentListDto>>>();

    [RequirePermission(Permissions.IdentificationControlCommentRead)]
    public async Task<Result<IdentificationControlCommentDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<IdentificationControlCommentDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.IdentificationControlCommentRead)]
    public async Task<Result<List<IdentificationControlCommentComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<IdentificationControlCommentComboDto>>>();
}
