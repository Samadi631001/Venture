using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskStrategy;
using RiskManagement.Domain.RiskStrategyAgg;
using RiskManagement.Domain.RiskStrategyAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskStrategyCommandHandler(IPositionContext current, IRiskStrategyRepository repository, IRiskStrategyService service)
    : ICommandHandlerAsync<CreateRiskStrategyDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskStrategyDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskStrategyDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskStrategyDto command)
    {
        var item = new RiskStrategy(current.UserGuid, current.PositionGuid)
        {
            LatinName = command.LatinName?.Trim(),
            Title = command.Title?.Trim(),
            QSPMScore = command.QSPMScore
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskStrategyDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskStrategy(current.UserGuid, current.PositionGuid)
        {
            LatinName = command.LatinName?.Trim(),
            Title = command.Title?.Trim(),
            QSPMScore = command.QSPMScore
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskStrategyDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
