using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.HdrStructure;
using RiskManagement.Domain.HdrStructureAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class HdrStructureQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<HdrStructureListDto>>>,
      IQueryHandlerAsync<Result<HdrStructureDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<HdrStructureComboDto>>>
{
    private IQueryable<HdrStructure> Items => context.HdrStructureRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<HdrStructureListDto>>> Handle() =>
        Result<List<HdrStructureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new HdrStructureListDto(x.Id, x.Guid, x.Revision, x.Desc, x.Seprator, x.FileType)).ToListAsync());

    public async Task<Result<HdrStructureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new HdrStructureDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.Seprator, x.FileType)).SingleOrDefaultAsync();
        return dto == null ? Result<HdrStructureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<HdrStructureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<HdrStructureComboDto>>> IQueryHandlerAsync<Result<List<HdrStructureComboDto>>>.Handle() =>
        Result<List<HdrStructureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new HdrStructureComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
