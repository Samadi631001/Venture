using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureProbability;
using RiskManagement.Domain.VentureProbabilityAgg;
using RiskManagement.Domain.VentureProbabilityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureProbabilityCommandHandler(IPositionContext current, IVentureProbabilityRepository repository, IVentureProbabilityService service)
    : ICommandHandlerAsync<CreateVentureProbabilityDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureProbabilityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureProbabilityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureProbabilityDto command)
    {
        var item = new VentureProbability(current.UserGuid, current.PositionGuid)
        {
            ProbabilityDescription = command.ProbabilityDescription?.Trim(),
            ProbabilityNumber = command.ProbabilityNumber,
            VentureColumnId = command.VentureColumnId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureProbabilityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureProbability(current.UserGuid, current.PositionGuid)
        {
            ProbabilityDescription = command.ProbabilityDescription?.Trim(),
            ProbabilityNumber = command.ProbabilityNumber,
            VentureColumnId = command.VentureColumnId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureProbabilityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
