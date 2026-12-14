using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalParameter;
using RiskManagement.Domain.EnvironmentalParameterAgg;
using RiskManagement.Domain.EnvironmentalParameterAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalParameterCommandHandler(IPositionContext current, IEnvironmentalParameterRepository repository, IEnvironmentalParameterService service)
    : ICommandHandlerAsync<CreateEnvironmentalParameterDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalParameterDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalParameterDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalParameterDto command)
    {
        var item = new EnvironmentalParameter(current.UserGuid, current.PositionGuid)
        {
            Parent = command.Parent,
            LevelNo = command.LevelNo,
            Code = command.Code,
            IsLastLevel = command.IsLastLevel,
            Title = command.Title?.Trim(),
            Score = command.Score,
            TotalCode = command.TotalCode?.Trim(),
            PollutantTitle = command.PollutantTitle?.Trim(),
            MeasuringUnit = command.MeasuringUnit?.Trim(),
            AcceptableLimit = command.AcceptableLimit?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalParameterDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalParameter(current.UserGuid, current.PositionGuid)
        {
            Parent = command.Parent,
            LevelNo = command.LevelNo,
            Code = command.Code,
            IsLastLevel = command.IsLastLevel,
            Title = command.Title?.Trim(),
            Score = command.Score,
            TotalCode = command.TotalCode?.Trim(),
            PollutantTitle = command.PollutantTitle?.Trim(),
            MeasuringUnit = command.MeasuringUnit?.Trim(),
            AcceptableLimit = command.AcceptableLimit?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalParameterDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
