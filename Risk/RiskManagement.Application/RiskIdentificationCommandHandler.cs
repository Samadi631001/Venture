using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskIdentification;
using RiskManagement.Domain.RiskIdentificationAgg;
using RiskManagement.Domain.RiskIdentificationAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskIdentificationCommandHandler(IPositionContext current, IRiskIdentificationRepository repository, IRiskIdentificationService service)
    : ICommandHandlerAsync<CreateRiskIdentificationDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskIdentificationDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskIdentificationDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskIdentificationDto command)
    {
        var item = new RiskIdentification(current.UserGuid, current.PositionGuid)
        {
            RiskDetailId = command.RiskDetailId,
            RiskHeaderId = command.RiskHeaderId,
            LocationType = command.LocationType,
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk?.Trim(),
            Identity = command.Identity?.Trim(),
            Date = command.Date?.Trim(),
            InternalRiskTypeIds = command.InternalRiskTypeIds?.Trim(),
            InternalRiskApproachIds = command.InternalRiskApproachIds?.Trim(),
            InternalRiskTypeId = command.InternalRiskTypeId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskIdentificationDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskIdentification(current.UserGuid, current.PositionGuid)
        {
            RiskDetailId = command.RiskDetailId,
            RiskHeaderId = command.RiskHeaderId,
            LocationType = command.LocationType,
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk?.Trim(),
            Identity = command.Identity?.Trim(),
            Date = command.Date?.Trim(),
            InternalRiskTypeIds = command.InternalRiskTypeIds?.Trim(),
            InternalRiskApproachIds = command.InternalRiskApproachIds?.Trim(),
            InternalRiskTypeId = command.InternalRiskTypeId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskIdentificationDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
