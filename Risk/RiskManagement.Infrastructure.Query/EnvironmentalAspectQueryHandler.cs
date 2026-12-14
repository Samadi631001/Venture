using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspect;
using RiskManagement.Domain.EnvironmentalAspectAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalAspectQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalAspectListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalAspectDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalAspectComboDto>>>
{
    private IQueryable<EnvironmentalAspect> Items => context.EnvironmentalAspects.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalAspectListDto>>> Handle() =>
        Result<List<EnvironmentalAspectListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAspectListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                ProcessType = x.ProcessType
            }).ToListAsync());

    public async Task<Result<EnvironmentalAspectDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalAspectDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                ProcessType = x.ProcessType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalAspectDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalAspectDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalAspectComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalAspectComboDto>>>.Handle() =>
        Result<List<EnvironmentalAspectComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAspectComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
