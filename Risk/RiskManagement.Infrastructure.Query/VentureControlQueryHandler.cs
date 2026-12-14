using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControl;
using RiskManagement.Domain.VentureControlAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureControlQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureControlListDto>>>,
      IQueryHandlerAsync<Result<VentureControlDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureControlComboDto>>>
{
    private IQueryable<VentureControl> Items => context.VentureControls.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureControlListDto>>> Handle() =>
        Result<List<VentureControlListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControlListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                JobHazardId = x.JobHazardId,
                EnvironmentalAssessmentDetailId = x.EnvironmentalAssessmentDetailId,
                VentureId = x.VentureId,
                Description = x.Description,
                Comment = x.Comment,
                VentureControlStatusId = x.VentureControlStatusId,
                Number = x.Number,
                ControlStatusDescription = x.ControlStatusDescription,
                CreationDate = x.CreationDate,
                VentureControlTypeId = x.VentureControlTypeId,
                VentureRelationList = x.VentureRelationList,
                DuplicatedId = x.DuplicatedId,
                ActionDate = x.ActionDate,
                FormDefinitionId = x.FormDefinitionId,
                LeadUnitGuid = x.LeadUnitGuid
            }).ToListAsync());

    public async Task<Result<VentureControlDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureControlDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                JobHazardId = x.JobHazardId,
                EnvironmentalAssessmentDetailId = x.EnvironmentalAssessmentDetailId,
                VentureId = x.VentureId,
                Description = x.Description,
                Comment = x.Comment,
                VentureControlStatusId = x.VentureControlStatusId,
                Number = x.Number,
                ControlStatusDescription = x.ControlStatusDescription,
                CreationDate = x.CreationDate,
                VentureControlTypeId = x.VentureControlTypeId,
                VentureRelationList = x.VentureRelationList,
                DuplicatedId = x.DuplicatedId,
                ActionDate = x.ActionDate,
                FormDefinitionId = x.FormDefinitionId,
                LeadUnitGuid = x.LeadUnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureControlDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureControlDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureControlComboDto>>> IQueryHandlerAsync<Result<List<VentureControlComboDto>>>.Handle() =>
        Result<List<VentureControlComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControlComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
