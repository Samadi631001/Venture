using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskSeverity;
using RiskManagement.Domain.RiskSeverityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskSeverityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskSeverityListDto>>>,
      IQueryHandlerAsync<Result<RiskSeverityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskSeverityComboDto>>>
{
    private IQueryable<RiskSeverity> Items => context.RiskSeverities.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskSeverityListDto>>> Handle() =>
        Result<List<RiskSeverityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskSeverityListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Abbreviation = x.Abbreviation,
                ApproachId = x.ApproachId,
                IsFormIdentity = x.IsFormIdentity
            }).ToListAsync());

    public async Task<Result<RiskSeverityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskSeverityDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Abbreviation = x.Abbreviation,
                ApproachId = x.ApproachId,
                IsFormIdentity = x.IsFormIdentity
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskSeverityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskSeverityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskSeverityComboDto>>> IQueryHandlerAsync<Result<List<RiskSeverityComboDto>>>.Handle() =>
        Result<List<RiskSeverityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskSeverityComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
