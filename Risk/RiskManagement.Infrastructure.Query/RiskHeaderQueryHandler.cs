using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskHeader;
using RiskManagement.Domain.RiskHeaderAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskHeaderQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskHeaderListDto>>>,
      IQueryHandlerAsync<Result<RiskHeaderDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskHeaderComboDto>>>
{
    private IQueryable<RiskHeader> Items => context.RiskHeaderRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskHeaderListDto>>> Handle() =>
        Result<List<RiskHeaderListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskHeaderListDto(x.Id, x.Guid, x.Revision, x.Date, x.No, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.RiskFormsFkey, x.FormHdrOuterFkey, x.UnitGuid)).ToListAsync());

    public async Task<Result<RiskHeaderDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskHeaderDetailDto(x.Id, x.Guid, x.Revision, x.Date, x.No, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.RiskFormsFkey, x.FormHdrOuterFkey, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskHeaderDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskHeaderDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskHeaderComboDto>>> IQueryHandlerAsync<Result<List<RiskHeaderComboDto>>>.Handle() =>
        Result<List<RiskHeaderComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskHeaderComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
