using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffectLink;
using RiskManagement.Domain.EnvironmentalEffectLinkAgg;
using RiskManagement.Domain.EnvironmentalEffectLinkAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalEffectLinkCommandHandler(IPositionContext current, IEnvironmentalEffectLinkRepository repository, IEnvironmentalEffectLinkService service)
    : ICommandHandlerAsync<CreateEnvironmentalEffectLinkDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalEffectLinkDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalEffectLinkDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalEffectLinkDto command)
    {
        var item = new EnvironmentalEffectLink(current.UserGuid, current.PositionGuid)
        {
            TableValueId = command.TableValueId,
            EnvironmentalAssessmentDetailId = command.EnvironmentalAssessmentDetailId,
            Type = command.Type
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalEffectLinkDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalEffectLink(current.UserGuid, current.PositionGuid)
        {
            TableValueId = command.TableValueId,
            EnvironmentalAssessmentDetailId = command.EnvironmentalAssessmentDetailId,
            Type = command.Type
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalEffectLinkDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
