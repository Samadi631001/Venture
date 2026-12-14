using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazard;
using RiskManagement.Domain.JobHazardAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardListDto>>>,
      IQueryHandlerAsync<Result<JobHazardDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardComboDto>>>
{
    private IQueryable<JobHazard> Items => context.JobHazards.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardListDto>>> Handle() =>
        Result<List<JobHazardListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardListDto
            {
                Stage = context.Workflows.IgnoreQueryFilters()
                    .Where(w => w.DocumentKind=="JobHazard" && w.DocumentGuid==x.Guid)
                    .OrderByDescending(w => w.Sequence).Select(w => w.Stage).FirstOrDefault() ?? 1,
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                CreationDate = x.CreationDate,
                Title = x.Title,
                HazardTypeId = x.HazardTypeId,
                FormNumber = x.FormNumber,
                FormDate = x.FormDate,
                ProcessPeriodId = x.ProcessPeriodId,
                ProcessStepId = x.ProcessStepId,
                NormalType = x.NormalType,
                SendType = x.SendType,
                JobHazardPeriodId = x.JobHazardPeriodId,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<JobHazardDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                CreationDate = x.CreationDate,
                Title = x.Title,
                HazardTypeId = x.HazardTypeId,
                FormNumber = x.FormNumber,
                FormDate = x.FormDate,
                ProcessPeriodId = x.ProcessPeriodId,
                ProcessStepId = x.ProcessStepId,
                NormalType = x.NormalType,
                SendType = x.SendType,
                JobHazardPeriodId = x.JobHazardPeriodId,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardComboDto>>> IQueryHandlerAsync<Result<List<JobHazardComboDto>>>.Handle() =>
        Result<List<JobHazardComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
