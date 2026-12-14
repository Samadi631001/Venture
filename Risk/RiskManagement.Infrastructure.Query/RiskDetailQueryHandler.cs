using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<RiskDetail> Items => context.RiskDetails.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskDetailListDto>>> Handle() =>
        Result<List<RiskDetailListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskDetailListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskHeaderId = x.RiskHeaderId,
                Description = x.Description,
                RiskTypeId = x.RiskTypeId,
                ConsequenceId = x.ConsequenceId,
                ProbabilityId = x.ProbabilityId,
                ExternalFormId = x.ExternalFormId,
                AmelType = x.AmelType,
                ApproachIds = x.ApproachIds
            }).ToListAsync());

    public async Task<Result<RiskDetailDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskDetailDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskHeaderId = x.RiskHeaderId,
                Description = x.Description,
                RiskTypeId = x.RiskTypeId,
                ConsequenceId = x.ConsequenceId,
                ProbabilityId = x.ProbabilityId,
                ExternalFormId = x.ExternalFormId,
                AmelType = x.AmelType,
                ApproachIds = x.ApproachIds
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskDetailDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskDetailDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskDetailComboDto>>> IQueryHandlerAsync<Result<List<RiskDetailComboDto>>>.Handle() =>
        Result<List<RiskDetailComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskDetailComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
