using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessDorehHdr;
using RiskManagement.Domain.ProcessDorehHdrAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ProcessDorehHdrQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ProcessDorehHdrListDto>>>,
      IQueryHandlerAsync<Result<ProcessDorehHdrDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ProcessDorehHdrComboDto>>>
{
    private IQueryable<ProcessDorehHdr> Items => context.ProcessDorehHdrRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ProcessDorehHdrListDto>>> Handle() =>
        Result<List<ProcessDorehHdrListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ProcessDorehHdrListDto(x.Id, x.Guid, x.Revision, x.Desc, x.TblFormsFkey)).ToListAsync());

    public async Task<Result<ProcessDorehHdrDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ProcessDorehHdrDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.TblFormsFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<ProcessDorehHdrDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ProcessDorehHdrDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ProcessDorehHdrComboDto>>> IQueryHandlerAsync<Result<List<ProcessDorehHdrComboDto>>>.Handle() =>
        Result<List<ProcessDorehHdrComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ProcessDorehHdrComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
