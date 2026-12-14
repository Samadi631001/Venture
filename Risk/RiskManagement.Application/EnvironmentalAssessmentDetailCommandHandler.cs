using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalAssessmentDetailCommandHandler(IPositionContext current, IEnvironmentalAssessmentDetailRepository repository, IEnvironmentalAssessmentDetailService service)
    : ICommandHandlerAsync<CreateEnvironmentalAssessmentDetailDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalAssessmentDetailDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalAssessmentDetailDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalAssessmentDetailDto command)
    {
        var item = new EnvironmentalAssessmentDetail(current.UserGuid, current.PositionGuid)
        {
            EnvironmentalAssessmentId = command.EnvironmentalAssessmentId,
            EnvironmentalActivityId = command.EnvironmentalActivityId,
            PhysicalScore = command.PhysicalScore,
            PhysicalId = command.PhysicalId,
            DischargeScore = command.DischargeScore,
            DischargeId = command.DischargeId,
            ToxicityScore = command.ToxicityScore,
            ToxicityId = command.ToxicityId,
            ControlScore = command.ControlScore,
            ControlId = command.ControlId,
            DegreeScore = command.DegreeScore,
            DegreeId = command.DegreeId,
            SensitivityScore = command.SensitivityScore,
            SensitivityId = command.SensitivityId,
            LifeCycleScore = command.LifeCycleScore,
            LifeCycleId = command.LifeCycleId,
            LegalRequirementScore = command.LegalRequirementScore,
            LegalRequirementId = command.LegalRequirementId,
            ResourceWasteScore = command.ResourceWasteScore,
            ResourceWasteId = command.ResourceWasteId,
            Quantity = command.Quantity,
            ProbabilityScore = command.ProbabilityScore,
            ProbabilityId = command.ProbabilityId,
            DetectionScore = command.DetectionScore,
            DetectabilityId = command.DetectabilityId,
            ControlCoefficient = command.ControlCoefficient,
            CoefficientId = command.CoefficientId,
            Actions = command.Actions?.Trim(),
            IsNormal = command.IsNormal,
            IsAbnormal = command.IsAbnormal,
            IsEmergency = command.IsEmergency,
            DangerType = command.DangerType?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalAssessmentDetailDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalAssessmentDetail(current.UserGuid, current.PositionGuid)
        {
            EnvironmentalAssessmentId = command.EnvironmentalAssessmentId,
            EnvironmentalActivityId = command.EnvironmentalActivityId,
            PhysicalScore = command.PhysicalScore,
            PhysicalId = command.PhysicalId,
            DischargeScore = command.DischargeScore,
            DischargeId = command.DischargeId,
            ToxicityScore = command.ToxicityScore,
            ToxicityId = command.ToxicityId,
            ControlScore = command.ControlScore,
            ControlId = command.ControlId,
            DegreeScore = command.DegreeScore,
            DegreeId = command.DegreeId,
            SensitivityScore = command.SensitivityScore,
            SensitivityId = command.SensitivityId,
            LifeCycleScore = command.LifeCycleScore,
            LifeCycleId = command.LifeCycleId,
            LegalRequirementScore = command.LegalRequirementScore,
            LegalRequirementId = command.LegalRequirementId,
            ResourceWasteScore = command.ResourceWasteScore,
            ResourceWasteId = command.ResourceWasteId,
            Quantity = command.Quantity,
            ProbabilityScore = command.ProbabilityScore,
            ProbabilityId = command.ProbabilityId,
            DetectionScore = command.DetectionScore,
            DetectabilityId = command.DetectabilityId,
            ControlCoefficient = command.ControlCoefficient,
            CoefficientId = command.CoefficientId,
            Actions = command.Actions?.Trim(),
            IsNormal = command.IsNormal,
            IsAbnormal = command.IsAbnormal,
            IsEmergency = command.IsEmergency,
            DangerType = command.DangerType?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalAssessmentDetailDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
