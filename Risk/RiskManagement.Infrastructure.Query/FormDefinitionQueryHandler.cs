using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.FormDefinition;
using RiskManagement.Domain.FormDefinitionAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class FormDefinitionQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<FormDefinitionListDto>>>,
      IQueryHandlerAsync<Result<FormDefinitionDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<FormDefinitionComboDto>>>
{
    private IQueryable<FormDefinition> Items => context.FormDefinitions.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<FormDefinitionListDto>>> Handle() =>
        Result<List<FormDefinitionListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new FormDefinitionListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description
            }).ToListAsync());

    public async Task<Result<FormDefinitionDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new FormDefinitionDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description
            }).SingleOrDefaultAsync();
        return dto == null ? Result<FormDefinitionDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<FormDefinitionDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<FormDefinitionComboDto>>> IQueryHandlerAsync<Result<List<FormDefinitionComboDto>>>.Handle() =>
        Result<List<FormDefinitionComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new FormDefinitionComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
