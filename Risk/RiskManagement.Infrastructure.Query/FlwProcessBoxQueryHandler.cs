using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.FlwProcessBox;
using RiskManagement.Domain.FlwProcessBoxAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class FlwProcessBoxQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<FlwProcessBoxListDto>>>,
      IQueryHandlerAsync<Result<FlwProcessBoxDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<FlwProcessBoxComboDto>>>
{
    private IQueryable<FlwProcessBox> Items => context.FlwProcessBoxRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<FlwProcessBoxListDto>>> Handle() =>
        Result<List<FlwProcessBoxListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new FlwProcessBoxListDto(x.Id, x.Guid, x.Revision, x.Desc1, x.Desc2)).ToListAsync());

    public async Task<Result<FlwProcessBoxDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new FlwProcessBoxDetailDto(x.Id, x.Guid, x.Revision, x.Desc1, x.Desc2)).SingleOrDefaultAsync();
        return dto == null ? Result<FlwProcessBoxDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<FlwProcessBoxDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<FlwProcessBoxComboDto>>> IQueryHandlerAsync<Result<List<FlwProcessBoxComboDto>>>.Handle() =>
        Result<List<FlwProcessBoxComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new FlwProcessBoxComboDto(x.Id, x.Guid, x.Desc1 ?? x.Id.ToString())).ToListAsync());
}
