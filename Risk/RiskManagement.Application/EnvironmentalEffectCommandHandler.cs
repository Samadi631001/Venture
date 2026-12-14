using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffect;
using RiskManagement.Domain.EnvironmentalEffectAgg;
using RiskManagement.Domain.EnvironmentalEffectAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalEffectCommandHandler(IPositionContext current, IEnvironmentalEffectRepository repository, IEnvironmentalEffectService service)
    : ICommandHandlerAsync<CreateEnvironmentalEffectDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalEffectDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalEffectDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalEffectDto command)
    {
        var item = new EnvironmentalEffect(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            ProcessType = command.ProcessType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalEffectDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalEffect(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            ProcessType = command.ProcessType
        };
        if (!await service.IsValidAsync(candidate, item.Id)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalEffectDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
