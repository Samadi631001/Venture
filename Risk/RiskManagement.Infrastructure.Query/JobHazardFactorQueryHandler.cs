using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardFactor;
using RiskManagement.Domain.JobHazardFactorAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardFactorQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardFactorListDto>>>,
      IQueryHandlerAsync<Result<JobHazardFactorDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardFactorComboDto>>>
{
    private IQueryable<JobHazardFactor> Items => context.JobHazardFactors.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardFactorListDto>>> Handle() =>
        Result<List<JobHazardFactorListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardFactorListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                JobHazardId = x.JobHazardId,
                Model = x.Model,
                CreationDate = x.CreationDate
            }).ToListAsync());

    public async Task<Result<JobHazardFactorDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardFactorDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                JobHazardId = x.JobHazardId,
                Model = x.Model,
                CreationDate = x.CreationDate
            }).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardFactorDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardFactorDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardFactorComboDto>>> IQueryHandlerAsync<Result<List<JobHazardFactorComboDto>>>.Handle() =>
        Result<List<JobHazardFactorComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardFactorComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
