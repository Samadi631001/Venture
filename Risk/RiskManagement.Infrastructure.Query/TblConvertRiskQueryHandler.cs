using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.TblConvertRisk;
using RiskManagement.Domain.TblConvertRiskAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class TblConvertRiskQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<TblConvertRiskListDto>>>,
      IQueryHandlerAsync<Result<TblConvertRiskDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<TblConvertRiskComboDto>>>
{
    private IQueryable<TblConvertRisk> Items => context.TblConvertRiskRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<TblConvertRiskListDto>>> Handle() =>
        Result<List<TblConvertRiskListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new TblConvertRiskListDto(x.Id, x.Guid, x.Revision, x.Type, x.Description, x.Probability, x.Consequence, x.RiskActions, x.RiskHdrFkey, x.Comment, x.RiskActionsPerior)).ToListAsync());

    public async Task<Result<TblConvertRiskDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new TblConvertRiskDetailDto(x.Id, x.Guid, x.Revision, x.Type, x.Description, x.Probability, x.Consequence, x.RiskActions, x.RiskHdrFkey, x.Comment, x.RiskActionsPerior)).SingleOrDefaultAsync();
        return dto == null ? Result<TblConvertRiskDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<TblConvertRiskDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<TblConvertRiskComboDto>>> IQueryHandlerAsync<Result<List<TblConvertRiskComboDto>>>.Handle() =>
        Result<List<TblConvertRiskComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new TblConvertRiskComboDto(x.Id, x.Guid, x.Description ?? x.Id.ToString())).ToListAsync());
}
