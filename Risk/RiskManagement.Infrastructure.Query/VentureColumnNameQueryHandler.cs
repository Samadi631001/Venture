using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumnName;
using RiskManagement.Domain.VentureColumnNameAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureColumnNameQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureColumnNameListDto>>>,
      IQueryHandlerAsync<Result<VentureColumnNameDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureColumnNameComboDto>>>
{
    private IQueryable<VentureColumnName> Items => context.VentureColumnNameRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureColumnNameListDto>>> Handle() =>
        Result<List<VentureColumnNameListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureColumnNameListDto(x.Id, x.Guid, x.Revision, x.Title, x.TblFormsId)).ToListAsync());

    public async Task<Result<VentureColumnNameDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureColumnNameDetailDto(x.Id, x.Guid, x.Revision, x.Title, x.TblFormsId)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureColumnNameDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureColumnNameDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureColumnNameComboDto>>> IQueryHandlerAsync<Result<List<VentureColumnNameComboDto>>>.Handle() =>
        Result<List<VentureColumnNameComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureColumnNameComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
