using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffects;
using RiskManagement.Domain.EnvEffectsAgg;
using RiskManagement.Domain.EnvEffectsAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvEffectsCommandHandler(IPositionContext current, IEnvEffectsRepository repository, IEnvEffectsService service)
    : ICommandHandlerAsync<CreateEnvEffectsDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvEffectsDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvEffectsDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvEffectsDto command)
    {
        var item = new EnvEffects
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Ptype = command.Ptype
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvEffectsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvEffects
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            Ptype = command.Ptype
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.Ptype = candidate.Ptype;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvEffectsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
