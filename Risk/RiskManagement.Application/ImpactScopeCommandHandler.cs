using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImpactScope;
using RiskManagement.Domain.ImpactScopeAgg;
using RiskManagement.Domain.ImpactScopeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ImpactScopeCommandHandler(IPositionContext current, IImpactScopeRepository repository, IImpactScopeService service)
    : ICommandHandlerAsync<CreateImpactScopeDto, Result<Guid>>,
      ICommandHandlerAsync<EditImpactScopeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteImpactScopeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateImpactScopeDto command)
    {
        var item = new ImpactScope(current.UserGuid, current.PositionGuid)
        {
            Title = command.Title?.Trim(),
            Score = command.Score,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditImpactScopeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ImpactScope(current.UserGuid, current.PositionGuid)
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

    public async Task<Result<bool>> Handle(DeleteImpactScopeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
