using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositive;
using RiskManagement.Domain.VenturePositiveAgg;
using RiskManagement.Domain.VenturePositiveAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VenturePositiveCommandHandler(IPositionContext current, IVenturePositiveRepository repository, IVenturePositiveService service)
    : ICommandHandlerAsync<CreateVenturePositiveDto, Result<Guid>>,
      ICommandHandlerAsync<EditVenturePositiveDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVenturePositiveDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVenturePositiveDto command)
    {
        var item = new VenturePositive
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            Desc = command.Desc?.Trim(),
            VenturePtype = command.VenturePtype,
            CreationDate = command.CreationDate?.Trim(),
            PositiveRiskTypeInsideId = command.PositiveRiskTypeInsideId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVenturePositiveDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VenturePositive
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            Desc = command.Desc?.Trim(),
            VenturePtype = command.VenturePtype,
            CreationDate = command.CreationDate?.Trim(),
            PositiveRiskTypeInsideId = command.PositiveRiskTypeInsideId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.VentureFkey = candidate.VentureFkey;
        item.Desc = candidate.Desc;
        item.VenturePtype = candidate.VenturePtype;
        item.CreationDate = candidate.CreationDate;
        item.PositiveRiskTypeInsideId = candidate.PositiveRiskTypeInsideId;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVenturePositiveDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
