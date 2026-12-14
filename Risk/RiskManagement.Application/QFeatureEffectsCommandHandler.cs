using Epc.Company.Query;
using RiskManagement.Application.Contracts.QFeatureEffects;
using RiskManagement.Domain.QFeatureEffectsAgg;
using RiskManagement.Domain.QFeatureEffectsAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class QFeatureEffectsCommandHandler(IPositionContext current, IQFeatureEffectsRepository repository, IQFeatureEffectsService service)
    : ICommandHandlerAsync<CreateQFeatureEffectsDto, Result<Guid>>,
      ICommandHandlerAsync<EditQFeatureEffectsDto, Result<bool>>,
      ICommandHandlerAsync<DeleteQFeatureEffectsDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateQFeatureEffectsDto command)
    {
        var item = new QFeatureEffects
        {
            PositionGuid = current.PositionGuid,
            ParameterFeatureEffectsId = command.ParameterFeatureEffectsId,
            ParameterQtyFeatureEffectsId = command.ParameterQtyFeatureEffectsId,
            EnvFeatureAndEffectsDtlId = command.EnvFeatureAndEffectsDtlId,
            Amount = command.Amount,
            ParameterFeatureEffectsGuid = command.ParameterFeatureEffectsGuid?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditQFeatureEffectsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new QFeatureEffects
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            ParameterFeatureEffectsId = command.ParameterFeatureEffectsId,
            ParameterQtyFeatureEffectsId = command.ParameterQtyFeatureEffectsId,
            EnvFeatureAndEffectsDtlId = command.EnvFeatureAndEffectsDtlId,
            Amount = command.Amount,
            ParameterFeatureEffectsGuid = command.ParameterFeatureEffectsGuid?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.ParameterFeatureEffectsId = candidate.ParameterFeatureEffectsId;
        item.ParameterQtyFeatureEffectsId = candidate.ParameterQtyFeatureEffectsId;
        item.EnvFeatureAndEffectsDtlId = candidate.EnvFeatureAndEffectsDtlId;
        item.Amount = candidate.Amount;
        item.ParameterFeatureEffectsGuid = candidate.ParameterFeatureEffectsGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteQFeatureEffectsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
