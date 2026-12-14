using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalAssessmentDetailQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalAssessmentDetailListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalAssessmentDetailDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalAssessmentDetailComboDto>>>
{
    private IQueryable<EnvironmentalAssessmentDetail> Items => context.EnvironmentalAssessmentDetails.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalAssessmentDetailListDto>>> Handle() =>
        Result<List<EnvironmentalAssessmentDetailListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAssessmentDetailListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                EnvironmentalAssessmentId = x.EnvironmentalAssessmentId,
                EnvironmentalActivityId = x.EnvironmentalActivityId,
                PhysicalScore = x.PhysicalScore,
                PhysicalId = x.PhysicalId,
                DischargeScore = x.DischargeScore,
                DischargeId = x.DischargeId,
                ToxicityScore = x.ToxicityScore,
                ToxicityId = x.ToxicityId,
                ControlScore = x.ControlScore,
                ControlId = x.ControlId,
                DegreeScore = x.DegreeScore,
                DegreeId = x.DegreeId,
                SensitivityScore = x.SensitivityScore,
                SensitivityId = x.SensitivityId,
                LifeCycleScore = x.LifeCycleScore,
                LifeCycleId = x.LifeCycleId,
                LegalRequirementScore = x.LegalRequirementScore,
                LegalRequirementId = x.LegalRequirementId,
                ResourceWasteScore = x.ResourceWasteScore,
                ResourceWasteId = x.ResourceWasteId,
                Quantity = x.Quantity,
                ProbabilityScore = x.ProbabilityScore,
                ProbabilityId = x.ProbabilityId,
                DetectionScore = x.DetectionScore,
                DetectabilityId = x.DetectabilityId,
                ControlCoefficient = x.ControlCoefficient,
                CoefficientId = x.CoefficientId,
                Actions = x.Actions,
                IsNormal = x.IsNormal,
                IsAbnormal = x.IsAbnormal,
                IsEmergency = x.IsEmergency,
                DangerType = x.DangerType
            }).ToListAsync());

    public async Task<Result<EnvironmentalAssessmentDetailDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalAssessmentDetailDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                EnvironmentalAssessmentId = x.EnvironmentalAssessmentId,
                EnvironmentalActivityId = x.EnvironmentalActivityId,
                PhysicalScore = x.PhysicalScore,
                PhysicalId = x.PhysicalId,
                DischargeScore = x.DischargeScore,
                DischargeId = x.DischargeId,
                ToxicityScore = x.ToxicityScore,
                ToxicityId = x.ToxicityId,
                ControlScore = x.ControlScore,
                ControlId = x.ControlId,
                DegreeScore = x.DegreeScore,
                DegreeId = x.DegreeId,
                SensitivityScore = x.SensitivityScore,
                SensitivityId = x.SensitivityId,
                LifeCycleScore = x.LifeCycleScore,
                LifeCycleId = x.LifeCycleId,
                LegalRequirementScore = x.LegalRequirementScore,
                LegalRequirementId = x.LegalRequirementId,
                ResourceWasteScore = x.ResourceWasteScore,
                ResourceWasteId = x.ResourceWasteId,
                Quantity = x.Quantity,
                ProbabilityScore = x.ProbabilityScore,
                ProbabilityId = x.ProbabilityId,
                DetectionScore = x.DetectionScore,
                DetectabilityId = x.DetectabilityId,
                ControlCoefficient = x.ControlCoefficient,
                CoefficientId = x.CoefficientId,
                Actions = x.Actions,
                IsNormal = x.IsNormal,
                IsAbnormal = x.IsAbnormal,
                IsEmergency = x.IsEmergency,
                DangerType = x.DangerType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalAssessmentDetailDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalAssessmentDetailDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalAssessmentDetailComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalAssessmentDetailComboDto>>>.Handle() =>
        Result<List<EnvironmentalAssessmentDetailComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAssessmentDetailComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
