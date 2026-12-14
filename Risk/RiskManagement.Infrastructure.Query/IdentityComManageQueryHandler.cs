using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComManage;
using RiskManagement.Domain.IdentityComManageAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class IdentityComManageQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<IdentityComManageListDto>>>,
      IQueryHandlerAsync<Result<IdentityComManageDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<IdentityComManageComboDto>>>
{
    private IQueryable<IdentityComManage> Items => context.IdentityComManageRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<IdentityComManageListDto>>> Handle() =>
        Result<List<IdentityComManageListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentityComManageListDto(x.Id, x.Guid, x.Revision, x.Desc, x.IdentityHdrFkey)).ToListAsync());

    public async Task<Result<IdentityComManageDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new IdentityComManageDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.IdentityHdrFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<IdentityComManageDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<IdentityComManageDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<IdentityComManageComboDto>>> IQueryHandlerAsync<Result<List<IdentityComManageComboDto>>>.Handle() =>
        Result<List<IdentityComManageComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentityComManageComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
