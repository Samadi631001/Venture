using Epc.Company.Query;
using RiskManagement.Application.Contracts.Strategy;
using RiskManagement.Domain.StrategyAgg;
using RiskManagement.Domain.StrategyAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class StrategyCommandHandler(IPositionContext current, IStrategyRepository repository, IStrategyService service)
    : ICommandHandlerAsync<CreateStrategyDto, Result<Guid>>,
      ICommandHandlerAsync<EditStrategyDto, Result<bool>>,
      ICommandHandlerAsync<DeleteStrategyDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateStrategyDto command)
    {
        var item = new Strategy
        {
            PositionGuid = current.PositionGuid,
            LatinName = command.LatinName?.Trim(),
            Title = command.Title?.Trim(),
            QSPMScore = command.QSPMScore
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditStrategyDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Strategy
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            LatinName = command.LatinName?.Trim(),
            Title = command.Title?.Trim(),
            QSPMScore = command.QSPMScore
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.LatinName = candidate.LatinName;
        item.Title = candidate.Title;
        item.QSPMScore = candidate.QSPMScore;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteStrategyDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
