using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormPermission;
using RiskManagement.Domain.RiskFormPermissionAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskFormPermissionQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskFormPermissionListDto>>>,
      IQueryHandlerAsync<Result<RiskFormPermissionDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskFormPermissionComboDto>>>
{
    private IQueryable<RiskFormPermission> Items => context.RiskFormPermissions.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskFormPermissionListDto>>> Handle() =>
        Result<List<RiskFormPermissionListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskFormPermissionListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskAssessmentFormId = x.RiskAssessmentFormId
            }).ToListAsync());

    public async Task<Result<RiskFormPermissionDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskFormPermissionDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RiskAssessmentFormId = x.RiskAssessmentFormId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskFormPermissionDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskFormPermissionDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskFormPermissionComboDto>>> IQueryHandlerAsync<Result<List<RiskFormPermissionComboDto>>>.Handle() =>
        Result<List<RiskFormPermissionComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskFormPermissionComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
