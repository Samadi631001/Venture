using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Impact;
using RiskManagement.Domain.ImpactAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ImpactQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ImpactListDto>>>,
      IQueryHandlerAsync<Result<ImpactDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ImpactComboDto>>>
{
    private IQueryable<Impact> Items => context.Impacts.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ImpactListDto>>> Handle() =>
        Result<List<ImpactListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImpactListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description
            }).ToListAsync());

    public async Task<Result<ImpactDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ImpactDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ImpactDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ImpactDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ImpactComboDto>>> IQueryHandlerAsync<Result<List<ImpactComboDto>>>.Handle() =>
        Result<List<ImpactComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImpactComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
