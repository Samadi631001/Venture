using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskRecord;
using RiskManagement.Domain.RiskRecordAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskRecordQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskRecordListDto>>>,
      IQueryHandlerAsync<Result<RiskRecordDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskRecordComboDto>>>
{
    private IQueryable<RiskRecord> Items => context.RiskRecords.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskRecordListDto>>> Handle() =>
        Result<List<RiskRecordListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskRecordListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskAssessmentFormId = x.RiskAssessmentFormId,
                Date = x.Date,
                ProcessType = x.ProcessType,
                GroupDescription = x.GroupDescription,
                Description = x.Description,
                FirstConsequence = x.FirstConsequence,
                SecondConsequence = x.SecondConsequence,
                ThirdConsequence = x.ThirdConsequence,
                Comment = x.Comment,
                TimeRisk = x.TimeRisk,
                LocationType = x.LocationType,
                Identity = x.Identity,
                InternalRiskTypeId = x.InternalRiskTypeId,
                RiskTypeId = x.RiskTypeId,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<RiskRecordDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskRecordDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskAssessmentFormId = x.RiskAssessmentFormId,
                Date = x.Date,
                ProcessType = x.ProcessType,
                GroupDescription = x.GroupDescription,
                Description = x.Description,
                FirstConsequence = x.FirstConsequence,
                SecondConsequence = x.SecondConsequence,
                ThirdConsequence = x.ThirdConsequence,
                Comment = x.Comment,
                TimeRisk = x.TimeRisk,
                LocationType = x.LocationType,
                Identity = x.Identity,
                InternalRiskTypeId = x.InternalRiskTypeId,
                RiskTypeId = x.RiskTypeId,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskRecordDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskRecordDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskRecordComboDto>>> IQueryHandlerAsync<Result<List<RiskRecordComboDto>>>.Handle() =>
        Result<List<RiskRecordComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskRecordComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.GroupDescription ?? x.Id.ToString()
            }).ToListAsync());
}
