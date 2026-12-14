using Epc.Company.Query;
using RiskManagement.Application.Contracts.ParameterFeatureEffects;
using RiskManagement.Domain.ParameterFeatureEffectsAgg;
using RiskManagement.Domain.ParameterFeatureEffectsAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ParameterFeatureEffectsCommandHandler(IPositionContext current, IParameterFeatureEffectsRepository repository, IParameterFeatureEffectsService service)
    : ICommandHandlerAsync<CreateParameterFeatureEffectsDto, Result<Guid>>,
      ICommandHandlerAsync<EditParameterFeatureEffectsDto, Result<bool>>,
      ICommandHandlerAsync<DeleteParameterFeatureEffectsDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateParameterFeatureEffectsDto command)
    {
        var item = new ParameterFeatureEffects
        {
            PositionGuid = current.PositionGuid,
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

    public async Task<Result<bool>> Handle(EditParameterFeatureEffectsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ParameterFeatureEffects
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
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
        item.Parent = candidate.Parent;
        item.LevelNo = candidate.LevelNo;
        item.Code = candidate.Code;
        item.IsLastLevel = candidate.IsLastLevel;
        item.Title = candidate.Title;
        item.Score = candidate.Score;
        item.TotalCode = candidate.TotalCode;
        item.PollutantTitle = candidate.PollutantTitle;
        item.MeasuringUnit = candidate.MeasuringUnit;
        item.AcceptableLimit = candidate.AcceptableLimit;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteParameterFeatureEffectsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
