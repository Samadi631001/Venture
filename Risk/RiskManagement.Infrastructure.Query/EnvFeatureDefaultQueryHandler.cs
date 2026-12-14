using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureDefault;
using RiskManagement.Domain.EnvFeatureDefaultAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvFeatureDefaultQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvFeatureDefaultListDto>>>,
      IQueryHandlerAsync<Result<EnvFeatureDefaultDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvFeatureDefaultComboDto>>>
{
    private IQueryable<EnvFeatureDefault> Items => context.EnvFeatureDefaultRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvFeatureDefaultListDto>>> Handle() =>
        Result<List<EnvFeatureDefaultListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureDefaultListDto(x.Id, x.Guid, x.Revision, x.Value, x.StartDate, x.EndDate, x.Series)).ToListAsync());

    public async Task<Result<EnvFeatureDefaultDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvFeatureDefaultDetailDto(x.Id, x.Guid, x.Revision, x.Value, x.StartDate, x.EndDate, x.Series)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvFeatureDefaultDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvFeatureDefaultDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvFeatureDefaultComboDto>>> IQueryHandlerAsync<Result<List<EnvFeatureDefaultComboDto>>>.Handle() =>
        Result<List<EnvFeatureDefaultComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureDefaultComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
