using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskMain;
using RiskManagement.Domain.RiskMainAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskMainQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskMainListDto>>>,
      IQueryHandlerAsync<Result<RiskMainDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskMainComboDto>>>
{
    private IQueryable<RiskMain> Items => context.RiskMainRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskMainListDto>>> Handle() =>
        Result<List<RiskMainListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskMainListDto(x.Id, x.Guid, x.Revision, x.RiskFormsFkey, x.Date, x.PType, x.GroupDesc, x.Desc, x.Payamad1, x.Payamad2, x.Payamad3, x.Comment, x.TimeRisk, x.LocationType, x.Identity, x.RiskTypeInsideFkey, x.RiskTypeFkey, x.UnitGuid)).ToListAsync());

    public async Task<Result<RiskMainDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskMainDetailDto(x.Id, x.Guid, x.Revision, x.RiskFormsFkey, x.Date, x.PType, x.GroupDesc, x.Desc, x.Payamad1, x.Payamad2, x.Payamad3, x.Comment, x.TimeRisk, x.LocationType, x.Identity, x.RiskTypeInsideFkey, x.RiskTypeFkey, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskMainDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskMainDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskMainComboDto>>> IQueryHandlerAsync<Result<List<RiskMainComboDto>>>.Handle() =>
        Result<List<RiskMainComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskMainComboDto(x.Id, x.Guid, x.GroupDesc ?? x.Id.ToString())).ToListAsync());
}
