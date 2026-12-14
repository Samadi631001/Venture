using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComControl;
using RiskManagement.Domain.IdentityComControlAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class IdentityComControlQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<IdentityComControlListDto>>>,
      IQueryHandlerAsync<Result<IdentityComControlDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<IdentityComControlComboDto>>>
{
    private IQueryable<IdentityComControl> Items => context.IdentityComControlRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<IdentityComControlListDto>>> Handle() =>
        Result<List<IdentityComControlListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentityComControlListDto(x.Id, x.Guid, x.Revision, x.Desc, x.IdentityHdrFkey)).ToListAsync());

    public async Task<Result<IdentityComControlDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new IdentityComControlDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.IdentityHdrFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<IdentityComControlDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<IdentityComControlDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<IdentityComControlComboDto>>> IQueryHandlerAsync<Result<List<IdentityComControlComboDto>>>.Handle() =>
        Result<List<IdentityComControlComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentityComControlComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
