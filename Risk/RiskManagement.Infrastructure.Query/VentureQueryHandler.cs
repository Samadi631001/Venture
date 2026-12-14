using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Venture;
using RiskManagement.Domain.VentureAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureListDto>>>,
      IQueryHandlerAsync<Result<VentureDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureComboDto>>>
{
    private IQueryable<Venture> Items => context.VentureRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureListDto>>> Handle() =>
        Result<List<VentureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureListDto(x.Id, x.Guid, x.Revision, x.RiskTypeInsideFkey, x.FormNumber, x.Vtype, x.Descript, x.VentureIdentity, x.CreationDate, x.DateWrite, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.ImpactFkey, x.TypeSend, x.PeriodFkey, x.VentureResponseFkey, x.TopReport, x.ManageChangeNo, x.UnitGuid)).ToListAsync());

    public async Task<Result<VentureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureDetailDto(x.Id, x.Guid, x.Revision, x.RiskTypeInsideFkey, x.FormNumber, x.Vtype, x.Descript, x.VentureIdentity, x.CreationDate, x.DateWrite, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.ImpactFkey, x.TypeSend, x.PeriodFkey, x.VentureResponseFkey, x.TopReport, x.ManageChangeNo, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureComboDto>>> IQueryHandlerAsync<Result<List<VentureComboDto>>>.Handle() =>
        Result<List<VentureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureComboDto(x.Id, x.Guid, x.Descript ?? x.Id.ToString())).ToListAsync());
}
