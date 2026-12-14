using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsDtl;
using RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg;
using RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvFeatureAndEffectsDtlCommandHandler(IPositionContext current, IEnvFeatureAndEffectsDtlRepository repository, IEnvFeatureAndEffectsDtlService service)
    : ICommandHandlerAsync<CreateEnvFeatureAndEffectsDtlDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvFeatureAndEffectsDtlDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvFeatureAndEffectsDtlDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvFeatureAndEffectsDtlDto command)
    {
        var item = new EnvFeatureAndEffectsDtl
        {
            PositionGuid = current.PositionGuid,
            EnvFeatureAndEffectsHdrFkey = command.EnvFeatureAndEffectsHdrFkey,
            EnvActivityFkey = command.EnvActivityFkey,
            SFiziki = command.SFiziki,
            PhsicalId = command.PhsicalId,
            SEnteshar = command.SEnteshar,
            DischargeId = command.DischargeId,
            SSami = command.SSami,
            TaxicId = command.TaxicId,
            SControl = command.SControl,
            ControlId = command.ControlId,
            SDegree = command.SDegree,
            DegreeId = command.DegreeId,
            SHasasiat = command.SHasasiat,
            SensitivityId = command.SensitivityId,
            SArzyabi = command.SArzyabi,
            LifeCycleId = command.LifeCycleId,
            SElzamat = command.SElzamat,
            LegalreqId = command.LegalreqId,
            STahlil = command.STahlil,
            WastOfReqId = command.WastOfReqId,
            QQty = command.QQty,
            PEhtemalVo = command.PEhtemalVo,
            ProbabiliddadId = command.ProbabiliddadId,
            DAshkar = command.DAshkar,
            DetectabilityId = command.DetectabilityId,
            CFZaribControl = command.CFZaribControl,
            CoefficientId = command.CoefficientId,
            Actions = command.Actions?.Trim(),
            IsNormal = command.IsNormal,
            IsnotNormal = command.IsnotNormal,
            IsEmergency = command.IsEmergency,
            DangerType = command.DangerType?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvFeatureAndEffectsDtlDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvFeatureAndEffectsDtl
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            EnvFeatureAndEffectsHdrFkey = command.EnvFeatureAndEffectsHdrFkey,
            EnvActivityFkey = command.EnvActivityFkey,
            SFiziki = command.SFiziki,
            PhsicalId = command.PhsicalId,
            SEnteshar = command.SEnteshar,
            DischargeId = command.DischargeId,
            SSami = command.SSami,
            TaxicId = command.TaxicId,
            SControl = command.SControl,
            ControlId = command.ControlId,
            SDegree = command.SDegree,
            DegreeId = command.DegreeId,
            SHasasiat = command.SHasasiat,
            SensitivityId = command.SensitivityId,
            SArzyabi = command.SArzyabi,
            LifeCycleId = command.LifeCycleId,
            SElzamat = command.SElzamat,
            LegalreqId = command.LegalreqId,
            STahlil = command.STahlil,
            WastOfReqId = command.WastOfReqId,
            QQty = command.QQty,
            PEhtemalVo = command.PEhtemalVo,
            ProbabiliddadId = command.ProbabiliddadId,
            DAshkar = command.DAshkar,
            DetectabilityId = command.DetectabilityId,
            CFZaribControl = command.CFZaribControl,
            CoefficientId = command.CoefficientId,
            Actions = command.Actions?.Trim(),
            IsNormal = command.IsNormal,
            IsnotNormal = command.IsnotNormal,
            IsEmergency = command.IsEmergency,
            DangerType = command.DangerType?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.EnvFeatureAndEffectsHdrFkey = candidate.EnvFeatureAndEffectsHdrFkey;
        item.EnvActivityFkey = candidate.EnvActivityFkey;
        item.SFiziki = candidate.SFiziki;
        item.PhsicalId = candidate.PhsicalId;
        item.SEnteshar = candidate.SEnteshar;
        item.DischargeId = candidate.DischargeId;
        item.SSami = candidate.SSami;
        item.TaxicId = candidate.TaxicId;
        item.SControl = candidate.SControl;
        item.ControlId = candidate.ControlId;
        item.SDegree = candidate.SDegree;
        item.DegreeId = candidate.DegreeId;
        item.SHasasiat = candidate.SHasasiat;
        item.SensitivityId = candidate.SensitivityId;
        item.SArzyabi = candidate.SArzyabi;
        item.LifeCycleId = candidate.LifeCycleId;
        item.SElzamat = candidate.SElzamat;
        item.LegalreqId = candidate.LegalreqId;
        item.STahlil = candidate.STahlil;
        item.WastOfReqId = candidate.WastOfReqId;
        item.QQty = candidate.QQty;
        item.PEhtemalVo = candidate.PEhtemalVo;
        item.ProbabiliddadId = candidate.ProbabiliddadId;
        item.DAshkar = candidate.DAshkar;
        item.DetectabilityId = candidate.DetectabilityId;
        item.CFZaribControl = candidate.CFZaribControl;
        item.CoefficientId = candidate.CoefficientId;
        item.Actions = candidate.Actions;
        item.IsNormal = candidate.IsNormal;
        item.IsnotNormal = candidate.IsnotNormal;
        item.IsEmergency = candidate.IsEmergency;
        item.DangerType = candidate.DangerType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvFeatureAndEffectsDtlDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
