using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureDefault;
using RiskManagement.Domain.EnvFeatureDefaultAgg;
using RiskManagement.Domain.EnvFeatureDefaultAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvFeatureDefaultCommandHandler(IPositionContext current, IEnvFeatureDefaultRepository repository, IEnvFeatureDefaultService service)
    : ICommandHandlerAsync<CreateEnvFeatureDefaultDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvFeatureDefaultDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvFeatureDefaultDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvFeatureDefaultDto command)
    {
        var item = new EnvFeatureDefault
        {
            PositionGuid = current.PositionGuid,
            Value = command.Value,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            Series = command.Series?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvFeatureDefaultDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvFeatureDefault
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Value = command.Value,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            Series = command.Series?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Value = candidate.Value;
        item.StartDate = candidate.StartDate;
        item.EndDate = candidate.EndDate;
        item.Series = candidate.Series;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvFeatureDefaultDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
