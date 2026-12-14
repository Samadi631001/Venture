using Epc.Company.Query;
using RiskManagement.Application.Contracts.Compatibility;
using RiskManagement.Domain.CompatibilityAgg;
using RiskManagement.Domain.CompatibilityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class CompatibilityCommandHandler(IPositionContext current, ICompatibilityRepository repository, ICompatibilityService service)
    : ICommandHandlerAsync<CreateCompatibilityDto, Result<Guid>>,
      ICommandHandlerAsync<EditCompatibilityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteCompatibilityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateCompatibilityDto command)
    {
        var item = new Compatibility(current.UserGuid, current.PositionGuid)
        {
            CompatibilityDescription = command.CompatibilityDescription?.Trim(),
            CompatibilityNumber = command.CompatibilityNumber,
            VentureColumnId = command.VentureColumnId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditCompatibilityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Compatibility(current.UserGuid, current.PositionGuid)
        {
            CompatibilityDescription = command.CompatibilityDescription?.Trim(),
            CompatibilityNumber = command.CompatibilityNumber,
            VentureColumnId = command.VentureColumnId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteCompatibilityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
