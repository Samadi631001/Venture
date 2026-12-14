using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateFeature;
using RiskManagement.Domain.EnvTemplateFeatureAgg;
using RiskManagement.Domain.EnvTemplateFeatureAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvTemplateFeatureCommandHandler(IPositionContext current, IEnvTemplateFeatureRepository repository, IEnvTemplateFeatureService service)
    : ICommandHandlerAsync<CreateEnvTemplateFeatureDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvTemplateFeatureDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvTemplateFeatureDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvTemplateFeatureDto command)
    {
        var item = new EnvTemplateFeature
        {
            PositionGuid = current.PositionGuid,
            TableFkey = command.TableFkey,
            EnvTemplateActivityFkey = command.EnvTemplateActivityFkey,
            PType = command.PType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvTemplateFeatureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvTemplateFeature
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            TableFkey = command.TableFkey,
            EnvTemplateActivityFkey = command.EnvTemplateActivityFkey,
            PType = command.PType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.TableFkey = candidate.TableFkey;
        item.EnvTemplateActivityFkey = candidate.EnvTemplateActivityFkey;
        item.PType = candidate.PType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvTemplateFeatureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
