using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Approach;
using RiskManagement.Domain.ApproachAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ApproachQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ApproachListDto>>>,
      IQueryHandlerAsync<Result<ApproachDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ApproachComboDto>>>
{
    private IQueryable<Approach> Items => context.Approaches.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ApproachListDto>>> Handle() =>
        Result<List<ApproachListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ApproachListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                ProcessType = x.ProcessType
            }).ToListAsync());

    public async Task<Result<ApproachDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ApproachDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                ProcessType = x.ProcessType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ApproachDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ApproachDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ApproachComboDto>>> IQueryHandlerAsync<Result<List<ApproachComboDto>>>.Handle() =>
        Result<List<ApproachComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ApproachComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
