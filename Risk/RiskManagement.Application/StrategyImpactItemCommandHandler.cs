using Epc.Company.Query;
using RiskManagement.Application.Contracts.StrategyImpactItem;
using RiskManagement.Domain.StrategyImpactItemAgg;
using RiskManagement.Domain.StrategyImpactItemAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class StrategyImpactItemCommandHandler(IPositionContext current, IStrategyImpactItemRepository repository, IStrategyImpactItemService service)
    : ICommandHandlerAsync<CreateStrategyImpactItemDto, Result<Guid>>,
      ICommandHandlerAsync<EditStrategyImpactItemDto, Result<bool>>,
      ICommandHandlerAsync<DeleteStrategyImpactItemDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateStrategyImpactItemDto command)
    {
        var item = new StrategyImpactItem(current.UserGuid, current.PositionGuid)
        {
            Title = command.Title?.Trim(),
            Score = command.Score
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditStrategyImpactItemDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new StrategyImpactItem(current.UserGuid, current.PositionGuid)
        {
            Title = command.Title?.Trim(),
            Score = command.Score
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteStrategyImpactItemDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
