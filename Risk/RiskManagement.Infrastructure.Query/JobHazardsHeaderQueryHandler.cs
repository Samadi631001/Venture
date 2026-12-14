using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsHeader;
using RiskManagement.Domain.JobHazardsHeaderAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardsHeaderQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardsHeaderListDto>>>,
      IQueryHandlerAsync<Result<JobHazardsHeaderDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardsHeaderComboDto>>>
{
    private IQueryable<JobHazardsHeader> Items => context.JobHazardsHeaderRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardsHeaderListDto>>> Handle() =>
        Result<List<JobHazardsHeaderListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsHeaderListDto(x.Id, x.Guid, x.Revision, x.CreationDate, x.Title, x.HazarsTypeId, x.FormNumber, x.FormDate, x.ProcessDorehHdrId, x.FlwProcBoxId, x.NormalType, x.TypeSend, x.JobHazardsPeriodId, x.UnitGuid)).ToListAsync());

    public async Task<Result<JobHazardsHeaderDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardsHeaderDetailDto(x.Id, x.Guid, x.Revision, x.CreationDate, x.Title, x.HazarsTypeId, x.FormNumber, x.FormDate, x.ProcessDorehHdrId, x.FlwProcBoxId, x.NormalType, x.TypeSend, x.JobHazardsPeriodId, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardsHeaderDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardsHeaderDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardsHeaderComboDto>>> IQueryHandlerAsync<Result<List<JobHazardsHeaderComboDto>>>.Handle() =>
        Result<List<JobHazardsHeaderComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsHeaderComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
