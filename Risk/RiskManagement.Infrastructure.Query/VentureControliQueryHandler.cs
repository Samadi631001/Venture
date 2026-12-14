using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControli;
using RiskManagement.Domain.VentureControliAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureControliQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureControliListDto>>>,
      IQueryHandlerAsync<Result<VentureControliDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureControliComboDto>>>
{
    private IQueryable<VentureControli> Items => context.VentureControliRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureControliListDto>>> Handle() =>
        Result<List<VentureControliListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControliListDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.Desc, x.Comment, x.VentureControliStateFkey, x.Number, x.VentureControliStateDesc, x.CreationDate, x.VentureControliTypeFkey, x.VentureRelationList, x.DuplicatedFkey, x.DateAction, x.TblFormsId, x.LeadUnitGuid)).ToListAsync());

    public async Task<Result<VentureControliDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureControliDetailDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.Desc, x.Comment, x.VentureControliStateFkey, x.Number, x.VentureControliStateDesc, x.CreationDate, x.VentureControliTypeFkey, x.VentureRelationList, x.DuplicatedFkey, x.DateAction, x.TblFormsId, x.LeadUnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureControliDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureControliDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureControliComboDto>>> IQueryHandlerAsync<Result<List<VentureControliComboDto>>>.Handle() =>
        Result<List<VentureControliComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControliComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
