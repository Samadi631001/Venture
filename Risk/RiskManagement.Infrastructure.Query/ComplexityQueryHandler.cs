using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Complexity;
using RiskManagement.Domain.ComplexityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ComplexityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ComplexityListDto>>>,
      IQueryHandlerAsync<Result<ComplexityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ComplexityComboDto>>>
{
    private IQueryable<Complexity> Items => context.ComplexityRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ComplexityListDto>>> Handle() =>
        Result<List<ComplexityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ComplexityListDto(x.Id, x.Guid, x.Revision, x.ComplexityDesc, x.ComplexityNo)).ToListAsync());

    public async Task<Result<ComplexityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ComplexityDetailDto(x.Id, x.Guid, x.Revision, x.ComplexityDesc, x.ComplexityNo)).SingleOrDefaultAsync();
        return dto == null ? Result<ComplexityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ComplexityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ComplexityComboDto>>> IQueryHandlerAsync<Result<List<ComplexityComboDto>>>.Handle() =>
        Result<List<ComplexityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ComplexityComboDto(x.Id, x.Guid, x.ComplexityDesc ?? x.Id.ToString())).ToListAsync());
}
