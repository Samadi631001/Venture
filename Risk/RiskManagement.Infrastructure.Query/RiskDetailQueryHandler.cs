using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskDetail;
using RiskManagement.Domain.RiskDetailAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskDetailQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskDetailListDto>>>,
      IQueryHandlerAsync<Result<RiskDetailDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskDetailComboDto>>>
{
    private IQueryable<RiskDetail> Items => context.RiskDetailRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskDetailListDto>>> Handle() =>
        Result<List<RiskDetailListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskDetailListDto(x.Id, x.Guid, x.Revision, x.RiskHdrFkey, x.Desc, x.RiskTypeFkey, x.ConsequenceFkey, x.ProbabilityFkey, x.FormOuterFkey, x.AmelType, x.ApproachListFkey)).ToListAsync());

    public async Task<Result<RiskDetailDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskDetailDetailDto(x.Id, x.Guid, x.Revision, x.RiskHdrFkey, x.Desc, x.RiskTypeFkey, x.ConsequenceFkey, x.ProbabilityFkey, x.FormOuterFkey, x.AmelType, x.ApproachListFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskDetailDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskDetailDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskDetailComboDto>>> IQueryHandlerAsync<Result<List<RiskDetailComboDto>>>.Handle() =>
        Result<List<RiskDetailComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskDetailComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
