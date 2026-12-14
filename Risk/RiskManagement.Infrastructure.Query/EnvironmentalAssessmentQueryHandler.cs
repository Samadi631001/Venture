using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessment;
using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalAssessmentQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalAssessmentListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalAssessmentDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalAssessmentComboDto>>>
{
    private IQueryable<EnvironmentalAssessment> Items => context.EnvironmentalAssessments.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalAssessmentListDto>>> Handle() =>
        Result<List<EnvironmentalAssessmentListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAssessmentListDto
            {
                Stage = context.Workflows.IgnoreQueryFilters()
                    .Where(w => w.DocumentKind=="EnvironmentalAssessment" && w.DocumentGuid==x.Guid)
                    .OrderByDescending(w => w.Sequence).Select(w => w.Stage).FirstOrDefault() ?? 1,
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                Year = x.Year,
                ProcessLevelId = x.ProcessLevelId,
                ProcessType = x.ProcessType,
                SendType = x.SendType,
                FormNumber = x.FormNumber,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<EnvironmentalAssessmentDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalAssessmentDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                Year = x.Year,
                ProcessLevelId = x.ProcessLevelId,
                ProcessType = x.ProcessType,
                SendType = x.SendType,
                FormNumber = x.FormNumber,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalAssessmentDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalAssessmentDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalAssessmentComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalAssessmentComboDto>>>.Handle() =>
        Result<List<EnvironmentalAssessmentComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAssessmentComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
