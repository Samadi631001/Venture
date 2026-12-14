using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ControlDetail;
using RiskManagement.Domain.ControlDetailAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ControlDetailQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ControlDetailListDto>>>,
      IQueryHandlerAsync<Result<ControlDetailDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ControlDetailComboDto>>>
{
    private IQueryable<ControlDetail> Items => context.ControlDetails.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ControlDetailListDto>>> Handle() =>
        Result<List<ControlDetailListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlDetailListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ControlHeaderId = x.ControlHeaderId,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                ProjectDetailId = x.ProjectDetailId,
                Description = x.Description,
                Resources = x.Resources,
                ExecutorPositionGuid = x.ExecutorPositionGuid
            }).ToListAsync());

    public async Task<Result<ControlDetailDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ControlDetailDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ControlHeaderId = x.ControlHeaderId,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                ProjectDetailId = x.ProjectDetailId,
                Description = x.Description,
                Resources = x.Resources,
                ExecutorPositionGuid = x.ExecutorPositionGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ControlDetailDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ControlDetailDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ControlDetailComboDto>>> IQueryHandlerAsync<Result<List<ControlDetailComboDto>>>.Handle() =>
        Result<List<ControlDetailComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlDetailComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
