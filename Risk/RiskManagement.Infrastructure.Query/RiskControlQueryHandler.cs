using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskControl;
using RiskManagement.Domain.RiskControlAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskControlQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskControlListDto>>>,
      IQueryHandlerAsync<Result<RiskControlDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskControlComboDto>>>
{
    private IQueryable<RiskControl> Items => context.RiskControls.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskControlListDto>>> Handle() =>
        Result<List<RiskControlListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskControlListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ProcessType = x.ProcessType,
                Comment = x.Comment,
                MasterId = x.MasterId,
                RiskAnalysisId = x.RiskAnalysisId,
                RiskRecordId = x.RiskRecordId
            }).ToListAsync());

    public async Task<Result<RiskControlDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskControlDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ProcessType = x.ProcessType,
                Comment = x.Comment,
                MasterId = x.MasterId,
                RiskAnalysisId = x.RiskAnalysisId,
                RiskRecordId = x.RiskRecordId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskControlDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskControlDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskControlComboDto>>> IQueryHandlerAsync<Result<List<RiskControlComboDto>>>.Handle() =>
        Result<List<RiskControlComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskControlComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
