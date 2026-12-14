using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAgent;
using RiskManagement.Domain.JobHazardsAgentAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardsAgentQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardsAgentListDto>>>,
      IQueryHandlerAsync<Result<JobHazardsAgentDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardsAgentComboDto>>>
{
    private IQueryable<JobHazardsAgent> Items => context.JobHazardsAgentRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardsAgentListDto>>> Handle() =>
        Result<List<JobHazardsAgentListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsAgentListDto(x.Id, x.Guid, x.Revision, x.Title, x.JobHazardsHdrId, x.Model, x.CreationDate)).ToListAsync());

    public async Task<Result<JobHazardsAgentDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardsAgentDetailDto(x.Id, x.Guid, x.Revision, x.Title, x.JobHazardsHdrId, x.Model, x.CreationDate)).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardsAgentDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardsAgentDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardsAgentComboDto>>> IQueryHandlerAsync<Result<List<JobHazardsAgentComboDto>>>.Handle() =>
        Result<List<JobHazardsAgentComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsAgentComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
