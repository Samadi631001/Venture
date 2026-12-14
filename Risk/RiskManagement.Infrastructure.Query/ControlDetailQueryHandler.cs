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
    private IQueryable<ControlDetail> Items => context.ControlDetailRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ControlDetailListDto>>> Handle() =>
        Result<List<ControlDetailListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlDetailListDto(x.Id, x.Guid, x.Revision, x.ControlHdrFkey, x.StartDate, x.EndDate, x.ProjectDtlFkey, x.Desc, x.Manabe, x.ExecutorPositionGuid)).ToListAsync());

    public async Task<Result<ControlDetailDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ControlDetailDetailDto(x.Id, x.Guid, x.Revision, x.ControlHdrFkey, x.StartDate, x.EndDate, x.ProjectDtlFkey, x.Desc, x.Manabe, x.ExecutorPositionGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<ControlDetailDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ControlDetailDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ControlDetailComboDto>>> IQueryHandlerAsync<Result<List<ControlDetailComboDto>>>.Handle() =>
        Result<List<ControlDetailComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlDetailComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
