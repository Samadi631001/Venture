using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffectsList;
using RiskManagement.Domain.EnvEffectsListAgg;
using RiskManagement.Domain.EnvEffectsListAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvEffectsListCommandHandler(IPositionContext current, IEnvEffectsListRepository repository, IEnvEffectsListService service)
    : ICommandHandlerAsync<CreateEnvEffectsListDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvEffectsListDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvEffectsListDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvEffectsListDto command)
    {
        var item = new EnvEffectsList
        {
            PositionGuid = current.PositionGuid,
            TableValueFkey = command.TableValueFkey,
            EnvFeatureAndEffectsDtlFkey = command.EnvFeatureAndEffectsDtlFkey,
            Type = command.Type
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvEffectsListDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvEffectsList
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            TableValueFkey = command.TableValueFkey,
            EnvFeatureAndEffectsDtlFkey = command.EnvFeatureAndEffectsDtlFkey,
            Type = command.Type
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.TableValueFkey = candidate.TableValueFkey;
        item.EnvFeatureAndEffectsDtlFkey = candidate.EnvFeatureAndEffectsDtlFkey;
        item.Type = candidate.Type;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvEffectsListDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
