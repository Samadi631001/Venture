using Epc.Company.Query;
using RiskManagement.Application.Contracts.Intensity;
using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.IntensityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class IntensityCommandHandler(IPositionContext current, IIntensityRepository repository, IIntensityService service)
    : ICommandHandlerAsync<CreateIntensityDto, Result<Guid>>,
      ICommandHandlerAsync<EditIntensityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteIntensityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateIntensityDto command)
    {
        var item = new Intensity
        {
            PositionGuid = current.PositionGuid,
            IntensityFactor = command.IntensityFactor,
            IntensityTitle = command.IntensityTitle?.Trim(),
            IntensityRange = command.IntensityRange?.Trim(),
            VentureColumnNameId = command.VentureColumnNameId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditIntensityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Intensity
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            IntensityFactor = command.IntensityFactor,
            IntensityTitle = command.IntensityTitle?.Trim(),
            IntensityRange = command.IntensityRange?.Trim(),
            VentureColumnNameId = command.VentureColumnNameId,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.IntensityFactor = candidate.IntensityFactor;
        item.IntensityTitle = candidate.IntensityTitle;
        item.IntensityRange = candidate.IntensityRange;
        item.VentureColumnNameId = candidate.VentureColumnNameId;
        item.VentureType = candidate.VentureType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteIntensityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
