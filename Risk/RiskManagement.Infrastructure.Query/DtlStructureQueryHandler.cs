using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DtlStructure;
using RiskManagement.Domain.DtlStructureAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class DtlStructureQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<DtlStructureListDto>>>,
      IQueryHandlerAsync<Result<DtlStructureDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<DtlStructureComboDto>>>
{
    private IQueryable<DtlStructure> Items => context.DtlStructureRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<DtlStructureListDto>>> Handle() =>
        Result<List<DtlStructureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DtlStructureListDto(x.Id, x.Guid, x.Revision, x.HdrStructureFkey, x.Radif, x.LName, x.FName, x.FldType, x.ColNo, x.CharCount, x.StartIndex)).ToListAsync());

    public async Task<Result<DtlStructureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new DtlStructureDetailDto(x.Id, x.Guid, x.Revision, x.HdrStructureFkey, x.Radif, x.LName, x.FName, x.FldType, x.ColNo, x.CharCount, x.StartIndex)).SingleOrDefaultAsync();
        return dto == null ? Result<DtlStructureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<DtlStructureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<DtlStructureComboDto>>> IQueryHandlerAsync<Result<List<DtlStructureComboDto>>>.Handle() =>
        Result<List<DtlStructureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DtlStructureComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
