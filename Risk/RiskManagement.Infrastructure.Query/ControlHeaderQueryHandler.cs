using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ControlHeader;
using RiskManagement.Domain.ControlHeaderAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ControlHeaderQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ControlHeaderListDto>>>,
      IQueryHandlerAsync<Result<ControlHeaderDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ControlHeaderComboDto>>>
{
    private IQueryable<ControlHeader> Items => context.ControlHeaderRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ControlHeaderListDto>>> Handle() =>
        Result<List<ControlHeaderListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlHeaderListDto(x.Id, x.Guid, x.Revision, x.Date, x.ProjectFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.Number, x.RiskDtlFkey, x.RiskHdrFkey)).ToListAsync());

    public async Task<Result<ControlHeaderDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ControlHeaderDetailDto(x.Id, x.Guid, x.Revision, x.Date, x.ProjectFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.Number, x.RiskDtlFkey, x.RiskHdrFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<ControlHeaderDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ControlHeaderDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ControlHeaderComboDto>>> IQueryHandlerAsync<Result<List<ControlHeaderComboDto>>>.Handle() =>
        Result<List<ControlHeaderComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlHeaderComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
