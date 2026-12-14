using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositive;
using RiskManagement.Domain.VenturePositiveAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VenturePositiveQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VenturePositiveListDto>>>,
      IQueryHandlerAsync<Result<VenturePositiveDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VenturePositiveComboDto>>>
{
    private IQueryable<VenturePositive> Items => context.VenturePositiveRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VenturePositiveListDto>>> Handle() =>
        Result<List<VenturePositiveListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VenturePositiveListDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.Desc, x.VenturePtype, x.CreationDate, x.PositiveRiskTypeInsideId)).ToListAsync());

    public async Task<Result<VenturePositiveDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VenturePositiveDetailDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.Desc, x.VenturePtype, x.CreationDate, x.PositiveRiskTypeInsideId)).SingleOrDefaultAsync();
        return dto == null ? Result<VenturePositiveDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VenturePositiveDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VenturePositiveComboDto>>> IQueryHandlerAsync<Result<List<VenturePositiveComboDto>>>.Handle() =>
        Result<List<VenturePositiveComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VenturePositiveComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
