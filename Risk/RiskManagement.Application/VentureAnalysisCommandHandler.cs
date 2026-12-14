using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAnalysis;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureAnalysisAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureAnalysisCommandHandler(IPositionContext current, IVentureAnalysisRepository repository, IVentureAnalysisService service)
    : ICommandHandlerAsync<CreateVentureAnalysisDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureAnalysisDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureAnalysisDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureAnalysisDto command)
    {
        var item = new VentureAnalysis(current.UserGuid, current.PositionGuid)
        {
            VentureId = command.VentureId,
            CreationDate = command.CreationDate?.Trim(),
            VentureProbabilityId = command.VentureProbabilityId,
            IntensityId = command.IntensityId,
            CompatibilityId = command.CompatibilityId,
            ComplexityId = command.ComplexityId,
            UrgencyId = command.UrgencyId,
            DurationId = command.DurationId,
            ImpactId = command.ImpactId,
            VenturePeriodId = command.VenturePeriodId,
            ProcessStepId = command.ProcessStepId,
            ProcessPeriodId = command.ProcessPeriodId,
            SendType = command.SendType,
            ImpactScopeId = command.ImpactScopeId,
            DominoEffectId = command.DominoEffectId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureAnalysisDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureAnalysis(current.UserGuid, current.PositionGuid)
        {
            VentureId = command.VentureId,
            CreationDate = command.CreationDate?.Trim(),
            VentureProbabilityId = command.VentureProbabilityId,
            IntensityId = command.IntensityId,
            CompatibilityId = command.CompatibilityId,
            ComplexityId = command.ComplexityId,
            UrgencyId = command.UrgencyId,
            DurationId = command.DurationId,
            ImpactId = command.ImpactId,
            VenturePeriodId = command.VenturePeriodId,
            ProcessStepId = command.ProcessStepId,
            ProcessPeriodId = command.ProcessPeriodId,
            SendType = command.SendType,
            ImpactScopeId = command.ImpactScopeId,
            DominoEffectId = command.DominoEffectId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureAnalysisDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
