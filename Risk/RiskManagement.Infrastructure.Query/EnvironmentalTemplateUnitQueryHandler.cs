using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Domain.EnvironmentalTemplateUnitAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalTemplateUnitQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalTemplateUnitListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalTemplateUnitDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalTemplateUnitComboDto>>>
{
    private IQueryable<EnvironmentalTemplateUnit> Items => context.EnvironmentalTemplateUnits.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalTemplateUnitListDto>>> Handle() =>
        Result<List<EnvironmentalTemplateUnitListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalTemplateUnitListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ProcessType = x.ProcessType,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<EnvironmentalTemplateUnitDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalTemplateUnitDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ProcessType = x.ProcessType,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalTemplateUnitDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalTemplateUnitDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalTemplateUnitComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalTemplateUnitComboDto>>>.Handle() =>
        Result<List<EnvironmentalTemplateUnitComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalTemplateUnitComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
