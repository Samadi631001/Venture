using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<Venture> Items => context.Ventures.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureListDto>>> Handle() =>
        Result<List<VentureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureListDto
            {
                Stage = context.Workflows.IgnoreQueryFilters()
                    .Where(w => w.DocumentKind=="Venture" && w.DocumentGuid==x.Guid)
                    .OrderByDescending(w => w.Sequence).Select(w => w.Stage).FirstOrDefault() ?? 1,
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                InternalRiskTypeId = x.InternalRiskTypeId,
                FormNumber = x.FormNumber,
                VentureType = x.VentureType,
                Description = x.Description,
                VentureIdentity = x.VentureIdentity,
                CreationDate = x.CreationDate,
                DateWrite = x.DateWrite,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                ImpactId = x.ImpactId,
                SendType = x.SendType,
                PeriodId = x.PeriodId,
                VentureResponseId = x.VentureResponseId,
                TopReport = x.TopReport,
                ManageChangeNo = x.ManageChangeNo,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<VentureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                InternalRiskTypeId = x.InternalRiskTypeId,
                FormNumber = x.FormNumber,
                VentureType = x.VentureType,
                Description = x.Description,
                VentureIdentity = x.VentureIdentity,
                CreationDate = x.CreationDate,
                DateWrite = x.DateWrite,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                ImpactId = x.ImpactId,
                SendType = x.SendType,
                PeriodId = x.PeriodId,
                VentureResponseId = x.VentureResponseId,
                TopReport = x.TopReport,
                ManageChangeNo = x.ManageChangeNo,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureComboDto>>> IQueryHandlerAsync<Result<List<VentureComboDto>>>.Handle() =>
        Result<List<VentureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
