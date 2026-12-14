using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskForm;
using RiskManagement.Domain.RiskFormAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskFormQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskFormListDto>>>,
      IQueryHandlerAsync<Result<RiskFormDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskFormComboDto>>>
{
    private IQueryable<RiskForm> Items => context.RiskFormRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskFormListDto>>> Handle() =>
        Result<List<RiskFormListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskFormListDto(x.Id, x.Guid, x.Revision, x.Name)).ToListAsync());

    public async Task<Result<RiskFormDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskFormDetailDto(x.Id, x.Guid, x.Revision, x.Name)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskFormDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskFormDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskFormComboDto>>> IQueryHandlerAsync<Result<List<RiskFormComboDto>>>.Handle() =>
        Result<List<RiskFormComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskFormComboDto(x.Id, x.Guid, x.Name ?? x.Id.ToString())).ToListAsync());
}
