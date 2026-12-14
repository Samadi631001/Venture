using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImportField;
using RiskManagement.Domain.ImportFieldAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ImportFieldQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ImportFieldListDto>>>,
      IQueryHandlerAsync<Result<ImportFieldDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ImportFieldComboDto>>>
{
    private IQueryable<ImportField> Items => context.ImportFields.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ImportFieldListDto>>> Handle() =>
        Result<List<ImportFieldListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImportFieldListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ImportLayoutId = x.ImportLayoutId,
                RowNumber = x.RowNumber,
                LName = x.LName,
                FName = x.FName,
                FieldType = x.FieldType,
                ColumnNumber = x.ColumnNumber,
                CharacterCount = x.CharacterCount,
                StartIndex = x.StartIndex
            }).ToListAsync());

    public async Task<Result<ImportFieldDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ImportFieldDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ImportLayoutId = x.ImportLayoutId,
                RowNumber = x.RowNumber,
                LName = x.LName,
                FName = x.FName,
                FieldType = x.FieldType,
                ColumnNumber = x.ColumnNumber,
                CharacterCount = x.CharacterCount,
                StartIndex = x.StartIndex
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ImportFieldDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ImportFieldDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ImportFieldComboDto>>> IQueryHandlerAsync<Result<List<ImportFieldComboDto>>>.Handle() =>
        Result<List<ImportFieldComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImportFieldComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
