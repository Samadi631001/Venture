using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskTypeInside;
using RiskManagement.Domain.RiskTypeInsideAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskTypeInsideQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskTypeInsideListDto>>>,
      IQueryHandlerAsync<Result<RiskTypeInsideDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskTypeInsideComboDto>>>
{
    private IQueryable<RiskTypeInside> Items => context.RiskTypeInsideRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskTypeInsideListDto>>> Handle() =>
        Result<List<RiskTypeInsideListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskTypeInsideListDto(x.Id, x.Guid, x.Revision, x.Desc, x.Type, x.RiskGroupName, x.Comment1, x.Comment2)).ToListAsync());

    public async Task<Result<RiskTypeInsideDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskTypeInsideDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.Type, x.RiskGroupName, x.Comment1, x.Comment2)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskTypeInsideDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskTypeInsideDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskTypeInsideComboDto>>> IQueryHandlerAsync<Result<List<RiskTypeInsideComboDto>>>.Handle() =>
        Result<List<RiskTypeInsideComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskTypeInsideComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
