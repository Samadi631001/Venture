using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Imediacy;
using RiskManagement.Domain.ImediacyAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ImediacyQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ImediacyListDto>>>,
      IQueryHandlerAsync<Result<ImediacyDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ImediacyComboDto>>>
{
    private IQueryable<Imediacy> Items => context.ImediacyRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ImediacyListDto>>> Handle() =>
        Result<List<ImediacyListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImediacyListDto(x.Id, x.Guid, x.Revision, x.ImediacyDesc, x.ImediacyNo, x.VentureType)).ToListAsync());

    public async Task<Result<ImediacyDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ImediacyDetailDto(x.Id, x.Guid, x.Revision, x.ImediacyDesc, x.ImediacyNo, x.VentureType)).SingleOrDefaultAsync();
        return dto == null ? Result<ImediacyDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ImediacyDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ImediacyComboDto>>> IQueryHandlerAsync<Result<List<ImediacyComboDto>>>.Handle() =>
        Result<List<ImediacyComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImediacyComboDto(x.Id, x.Guid, x.ImediacyDesc ?? x.Id.ToString())).ToListAsync());
}
