using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureStrategyImpact;
using RiskManagement.Domain.VentureStrategyImpactAgg;
using RiskManagement.Domain.VentureStrategyImpactAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureStrategyImpactCommandHandler(IPositionContext current, IVentureStrategyImpactRepository repository, IVentureStrategyImpactService service)
    : ICommandHandlerAsync<CreateVentureStrategyImpactDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureStrategyImpactDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureStrategyImpactDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureStrategyImpactDto command)
    {
        var item = new VentureStrategyImpact
        {
            PositionGuid = current.PositionGuid,
            VentureId = command.VentureId,
            StrategyId = command.StrategyId,
            ImpactItemId = command.ImpactItemId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureStrategyImpactDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureStrategyImpact
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            VentureId = command.VentureId,
            StrategyId = command.StrategyId,
            ImpactItemId = command.ImpactItemId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.VentureId = candidate.VentureId;
        item.StrategyId = candidate.StrategyId;
        item.ImpactItemId = candidate.ImpactItemId;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureStrategyImpactDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
