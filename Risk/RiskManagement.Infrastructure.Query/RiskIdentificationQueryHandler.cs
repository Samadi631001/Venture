using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskIdentification;
using RiskManagement.Domain.RiskIdentificationAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskIdentificationQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskIdentificationListDto>>>,
      IQueryHandlerAsync<Result<RiskIdentificationDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskIdentificationComboDto>>>
{
    private IQueryable<RiskIdentification> Items => context.RiskIdentifications.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskIdentificationListDto>>> Handle() =>
        Result<List<RiskIdentificationListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskIdentificationListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskDetailId = x.RiskDetailId,
                RiskHeaderId = x.RiskHeaderId,
                LocationType = x.LocationType,
                Comment = x.Comment,
                TimeRisk = x.TimeRisk,
                Identity = x.Identity,
                Date = x.Date,
                InternalRiskTypeIds = x.InternalRiskTypeIds,
                InternalRiskApproachIds = x.InternalRiskApproachIds,
                InternalRiskTypeId = x.InternalRiskTypeId
            }).ToListAsync());

    public async Task<Result<RiskIdentificationDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskIdentificationDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskDetailId = x.RiskDetailId,
                RiskHeaderId = x.RiskHeaderId,
                LocationType = x.LocationType,
                Comment = x.Comment,
                TimeRisk = x.TimeRisk,
                Identity = x.Identity,
                Date = x.Date,
                InternalRiskTypeIds = x.InternalRiskTypeIds,
                InternalRiskApproachIds = x.InternalRiskApproachIds,
                InternalRiskTypeId = x.InternalRiskTypeId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskIdentificationDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskIdentificationDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskIdentificationComboDto>>> IQueryHandlerAsync<Result<List<RiskIdentificationComboDto>>>.Handle() =>
        Result<List<RiskIdentificationComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskIdentificationComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
