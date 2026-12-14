using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumn;
using RiskManagement.Domain.VentureColumnAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureColumnQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureColumnListDto>>>,
      IQueryHandlerAsync<Result<VentureColumnDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureColumnComboDto>>>
{
    private IQueryable<VentureColumn> Items => context.VentureColumns.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureColumnListDto>>> Handle() =>
        Result<List<VentureColumnListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureColumnListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                FormDefinitionId = x.FormDefinitionId
            }).ToListAsync());

    public async Task<Result<VentureColumnDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureColumnDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                FormDefinitionId = x.FormDefinitionId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureColumnDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureColumnDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureColumnComboDto>>> IQueryHandlerAsync<Result<List<VentureColumnComboDto>>>.Handle() =>
        Result<List<VentureColumnComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureColumnComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
