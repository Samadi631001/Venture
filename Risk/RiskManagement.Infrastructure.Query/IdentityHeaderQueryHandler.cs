using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityHeader;
using RiskManagement.Domain.IdentityHeaderAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class IdentityHeaderQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<IdentityHeaderListDto>>>,
      IQueryHandlerAsync<Result<IdentityHeaderDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<IdentityHeaderComboDto>>>
{
    private IQueryable<IdentityHeader> Items => context.IdentityHeaderRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<IdentityHeaderListDto>>> Handle() =>
        Result<List<IdentityHeaderListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentityHeaderListDto(x.Id, x.Guid, x.Revision, x.RiskDtlFkey, x.RiskHdrFkey, x.LocationType, x.Comment, x.TimeRisk, x.Identity, x.Date, x.RiskTypeInsideListFkey, x.RiskTypeInsideListRoykardFkey, x.RiskTypeInsideFkey)).ToListAsync());

    public async Task<Result<IdentityHeaderDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new IdentityHeaderDetailDto(x.Id, x.Guid, x.Revision, x.RiskDtlFkey, x.RiskHdrFkey, x.LocationType, x.Comment, x.TimeRisk, x.Identity, x.Date, x.RiskTypeInsideListFkey, x.RiskTypeInsideListRoykardFkey, x.RiskTypeInsideFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<IdentityHeaderDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<IdentityHeaderDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<IdentityHeaderComboDto>>> IQueryHandlerAsync<Result<List<IdentityHeaderComboDto>>>.Handle() =>
        Result<List<IdentityHeaderComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentityHeaderComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
