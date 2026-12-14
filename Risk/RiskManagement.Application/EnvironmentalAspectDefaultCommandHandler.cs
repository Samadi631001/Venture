using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Domain.EnvironmentalAspectDefaultAgg;
using RiskManagement.Domain.EnvironmentalAspectDefaultAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalAspectDefaultCommandHandler(IPositionContext current, IEnvironmentalAspectDefaultRepository repository, IEnvironmentalAspectDefaultService service)
    : ICommandHandlerAsync<CreateEnvironmentalAspectDefaultDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalAspectDefaultDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalAspectDefaultDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalAspectDefaultDto command)
    {
        var item = new EnvironmentalAspectDefault(current.UserGuid, current.PositionGuid)
        {
            Value = command.Value,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            Series = command.Series?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalAspectDefaultDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalAspectDefault(current.UserGuid, current.PositionGuid)
        {
            Value = command.Value,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            Series = command.Series?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalAspectDefaultDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
