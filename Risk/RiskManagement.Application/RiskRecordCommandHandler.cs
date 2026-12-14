using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskRecord;
using RiskManagement.Domain.RiskRecordAgg;
using RiskManagement.Domain.RiskRecordAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskRecordCommandHandler(IPositionContext current, IRiskRecordRepository repository, IRiskRecordService service)
    : ICommandHandlerAsync<CreateRiskRecordDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskRecordDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskRecordDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskRecordDto command)
    {
        var item = new RiskRecord(current.UserGuid, current.PositionGuid)
        {
            RiskAssessmentFormId = command.RiskAssessmentFormId,
            Date = command.Date?.Trim(),
            ProcessType = command.ProcessType,
            GroupDescription = command.GroupDescription?.Trim(),
            Description = command.Description?.Trim(),
            FirstConsequence = command.FirstConsequence?.Trim(),
            SecondConsequence = command.SecondConsequence?.Trim(),
            ThirdConsequence = command.ThirdConsequence?.Trim(),
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk,
            LocationType = command.LocationType,
            Identity = command.Identity,
            InternalRiskTypeId = command.InternalRiskTypeId,
            RiskTypeId = command.RiskTypeId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskRecordDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskRecord(current.UserGuid, current.PositionGuid)
        {
            RiskAssessmentFormId = command.RiskAssessmentFormId,
            Date = command.Date?.Trim(),
            ProcessType = command.ProcessType,
            GroupDescription = command.GroupDescription?.Trim(),
            Description = command.Description?.Trim(),
            FirstConsequence = command.FirstConsequence?.Trim(),
            SecondConsequence = command.SecondConsequence?.Trim(),
            ThirdConsequence = command.ThirdConsequence?.Trim(),
            Comment = command.Comment?.Trim(),
            TimeRisk = command.TimeRisk,
            LocationType = command.LocationType,
            Identity = command.Identity,
            InternalRiskTypeId = command.InternalRiskTypeId,
            RiskTypeId = command.RiskTypeId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskRecordDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
