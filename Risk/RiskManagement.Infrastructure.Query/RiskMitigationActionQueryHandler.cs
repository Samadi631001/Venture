using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskMitigationAction;
using RiskManagement.Domain.RiskMitigationActionAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskMitigationActionQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskMitigationActionListDto>>>,
      IQueryHandlerAsync<Result<RiskMitigationActionDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskMitigationActionComboDto>>>
{
    private IQueryable<RiskMitigationAction> Items => context.RiskMitigationActions.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskMitigationActionListDto>>> Handle() =>
        Result<List<RiskMitigationActionListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskMitigationActionListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                RiskDetailId = x.RiskDetailId,
                State = x.State
            }).ToListAsync());

    public async Task<Result<RiskMitigationActionDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskMitigationActionDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                RiskDetailId = x.RiskDetailId,
                State = x.State
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskMitigationActionDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskMitigationActionDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskMitigationActionComboDto>>> IQueryHandlerAsync<Result<List<RiskMitigationActionComboDto>>>.Handle() =>
        Result<List<RiskMitigationActionComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskMitigationActionComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
