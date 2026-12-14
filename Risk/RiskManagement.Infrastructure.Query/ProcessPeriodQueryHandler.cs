using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessPeriod;
using RiskManagement.Domain.ProcessPeriodAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ProcessPeriodQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ProcessPeriodListDto>>>,
      IQueryHandlerAsync<Result<ProcessPeriodDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ProcessPeriodComboDto>>>
{
    private IQueryable<ProcessPeriod> Items => context.ProcessPeriods.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ProcessPeriodListDto>>> Handle() =>
        Result<List<ProcessPeriodListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ProcessPeriodListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                FormDefinitionId = x.FormDefinitionId
            }).ToListAsync());

    public async Task<Result<ProcessPeriodDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ProcessPeriodDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                FormDefinitionId = x.FormDefinitionId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ProcessPeriodDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ProcessPeriodDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ProcessPeriodComboDto>>> IQueryHandlerAsync<Result<List<ProcessPeriodComboDto>>>.Handle() =>
        Result<List<ProcessPeriodComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ProcessPeriodComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
