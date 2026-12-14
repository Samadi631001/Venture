using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeature;
using RiskManagement.Domain.EnvFeatureAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvFeatureQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvFeatureListDto>>>,
      IQueryHandlerAsync<Result<EnvFeatureDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvFeatureComboDto>>>
{
    private IQueryable<EnvFeature> Items => context.EnvFeatureRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvFeatureListDto>>> Handle() =>
        Result<List<EnvFeatureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureListDto(x.Id, x.Guid, x.Revision, x.Desc, x.PType)).ToListAsync());

    public async Task<Result<EnvFeatureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvFeatureDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.PType)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvFeatureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvFeatureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvFeatureComboDto>>> IQueryHandlerAsync<Result<List<EnvFeatureComboDto>>>.Handle() =>
        Result<List<EnvFeatureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
