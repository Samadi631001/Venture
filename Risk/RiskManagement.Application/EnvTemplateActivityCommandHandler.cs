using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateActivity;
using RiskManagement.Domain.EnvTemplateActivityAgg;
using RiskManagement.Domain.EnvTemplateActivityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvTemplateActivityCommandHandler(IPositionContext current, IEnvTemplateActivityRepository repository, IEnvTemplateActivityService service)
    : ICommandHandlerAsync<CreateEnvTemplateActivityDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvTemplateActivityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvTemplateActivityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvTemplateActivityDto command)
    {
        var item = new EnvTemplateActivity
        {
            PositionGuid = current.PositionGuid,
            EnvActivityFkey = command.EnvActivityFkey,
            EnvTemplateOfficeFkey = command.EnvTemplateOfficeFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvTemplateActivityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvTemplateActivity
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            EnvActivityFkey = command.EnvActivityFkey,
            EnvTemplateOfficeFkey = command.EnvTemplateOfficeFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.EnvActivityFkey = candidate.EnvActivityFkey;
        item.EnvTemplateOfficeFkey = candidate.EnvTemplateOfficeFkey;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvTemplateActivityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
