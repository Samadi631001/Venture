using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoEffect;
using RiskManagement.Domain.DominoEffectAgg;
using RiskManagement.Domain.DominoEffectAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class DominoEffectCommandHandler(IPositionContext current, IDominoEffectRepository repository, IDominoEffectService service)
    : ICommandHandlerAsync<CreateDominoEffectDto, Result<Guid>>,
      ICommandHandlerAsync<EditDominoEffectDto, Result<bool>>,
      ICommandHandlerAsync<DeleteDominoEffectDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateDominoEffectDto command)
    {
        var item = new DominoEffect(current.UserGuid, current.PositionGuid)
        {
            Title = command.Title?.Trim(),
            Score = command.Score,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditDominoEffectDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new DominoEffect(current.UserGuid, current.PositionGuid)
        {
            Title = command.Title?.Trim(),
            Score = command.Score,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteDominoEffectDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
