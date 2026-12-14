using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateOffice;
using RiskManagement.Domain.EnvTemplateOfficeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvTemplateOfficeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvTemplateOfficeListDto>>>,
      IQueryHandlerAsync<Result<EnvTemplateOfficeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvTemplateOfficeComboDto>>>
{
    private IQueryable<EnvTemplateOffice> Items => context.EnvTemplateOfficeRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvTemplateOfficeListDto>>> Handle() =>
        Result<List<EnvTemplateOfficeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvTemplateOfficeListDto(x.Id, x.Guid, x.Revision, x.Ptype, x.UnitGuid)).ToListAsync());

    public async Task<Result<EnvTemplateOfficeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvTemplateOfficeDetailDto(x.Id, x.Guid, x.Revision, x.Ptype, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvTemplateOfficeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvTemplateOfficeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvTemplateOfficeComboDto>>> IQueryHandlerAsync<Result<List<EnvTemplateOfficeComboDto>>>.Handle() =>
        Result<List<EnvTemplateOfficeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvTemplateOfficeComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
