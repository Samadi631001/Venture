using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskControl;
using RiskManagement.Domain.RiskControlAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskControlQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskControlListDto>>>,
      IQueryHandlerAsync<Result<RiskControlDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskControlComboDto>>>
{
    private IQueryable<RiskControl> Items => context.RiskControlRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskControlListDto>>> Handle() =>
        Result<List<RiskControlListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskControlListDto(x.Id, x.Guid, x.Revision, x.PType, x.Comment, x.TblMasterFkey, x.RiskAnalizeFkey, x.RiskMainFkey)).ToListAsync());

    public async Task<Result<RiskControlDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskControlDetailDto(x.Id, x.Guid, x.Revision, x.PType, x.Comment, x.TblMasterFkey, x.RiskAnalizeFkey, x.RiskMainFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskControlDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskControlDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskControlComboDto>>> IQueryHandlerAsync<Result<List<RiskControlComboDto>>>.Handle() =>
        Result<List<RiskControlComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskControlComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
