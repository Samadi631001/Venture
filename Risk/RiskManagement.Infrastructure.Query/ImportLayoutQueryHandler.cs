using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImportLayout;
using RiskManagement.Domain.ImportLayoutAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ImportLayoutQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ImportLayoutListDto>>>,
      IQueryHandlerAsync<Result<ImportLayoutDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ImportLayoutComboDto>>>
{
    private IQueryable<ImportLayout> Items => context.ImportLayouts.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ImportLayoutListDto>>> Handle() =>
        Result<List<ImportLayoutListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImportLayoutListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Separator = x.Separator,
                FileType = x.FileType
            }).ToListAsync());

    public async Task<Result<ImportLayoutDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ImportLayoutDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Separator = x.Separator,
                FileType = x.FileType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ImportLayoutDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ImportLayoutDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ImportLayoutComboDto>>> IQueryHandlerAsync<Result<List<ImportLayoutComboDto>>>.Handle() =>
        Result<List<ImportLayoutComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImportLayoutComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
