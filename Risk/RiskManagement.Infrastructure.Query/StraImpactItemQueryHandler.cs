using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.StraImpactItem;
using RiskManagement.Domain.StraImpactItemAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class StraImpactItemQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<StraImpactItemListDto>>>,
      IQueryHandlerAsync<Result<StraImpactItemDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<StraImpactItemComboDto>>>
{
    private IQueryable<StraImpactItem> Items => context.StraImpactItemRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<StraImpactItemListDto>>> Handle() =>
        Result<List<StraImpactItemListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new StraImpactItemListDto(x.Id, x.Guid, x.Revision, x.Title, x.Score)).ToListAsync());

    public async Task<Result<StraImpactItemDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new StraImpactItemDetailDto(x.Id, x.Guid, x.Revision, x.Title, x.Score)).SingleOrDefaultAsync();
        return dto == null ? Result<StraImpactItemDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<StraImpactItemDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<StraImpactItemComboDto>>> IQueryHandlerAsync<Result<List<StraImpactItemComboDto>>>.Handle() =>
        Result<List<StraImpactItemComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new StraImpactItemComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
