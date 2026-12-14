using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskSeverity;
using RiskManagement.Domain.RiskSeverityAgg;
using RiskManagement.Domain.RiskSeverityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskSeverityCommandHandler(IPositionContext current, IRiskSeverityRepository repository, IRiskSeverityService service)
    : ICommandHandlerAsync<CreateRiskSeverityDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskSeverityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskSeverityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskSeverityDto command)
    {
        var item = new RiskSeverity(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Abbreviation = command.Abbreviation?.Trim(),
            ApproachId = command.ApproachId,
            IsFormIdentity = command.IsFormIdentity
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskSeverityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskSeverity(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Abbreviation = command.Abbreviation?.Trim(),
            ApproachId = command.ApproachId,
            IsFormIdentity = command.IsFormIdentity
        };
        if (!await service.IsValidAsync(candidate, item.Id)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskSeverityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
