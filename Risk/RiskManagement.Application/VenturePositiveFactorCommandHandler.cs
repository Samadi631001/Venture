using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositiveFactor;
using RiskManagement.Domain.VenturePositiveFactorAgg;
using RiskManagement.Domain.VenturePositiveFactorAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VenturePositiveFactorCommandHandler(IPositionContext current, IVenturePositiveFactorRepository repository, IVenturePositiveFactorService service)
    : ICommandHandlerAsync<CreateVenturePositiveFactorDto, Result<Guid>>,
      ICommandHandlerAsync<EditVenturePositiveFactorDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVenturePositiveFactorDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVenturePositiveFactorDto command)
    {
        var item = new VenturePositiveFactor(current.UserGuid, current.PositionGuid)
        {
            VentureId = command.VentureId,
            Description = command.Description?.Trim(),
            VenturePtype = command.VenturePtype,
            CreationDate = command.CreationDate?.Trim(),
            PositiveRiskTypeInsideId = command.PositiveRiskTypeInsideId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVenturePositiveFactorDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VenturePositiveFactor(current.UserGuid, current.PositionGuid)
        {
            VentureId = command.VentureId,
            Description = command.Description?.Trim(),
            VenturePtype = command.VenturePtype,
            CreationDate = command.CreationDate?.Trim(),
            PositiveRiskTypeInsideId = command.PositiveRiskTypeInsideId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVenturePositiveFactorDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
