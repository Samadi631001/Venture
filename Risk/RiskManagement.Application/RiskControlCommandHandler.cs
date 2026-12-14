using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskControl;
using RiskManagement.Domain.RiskControlAgg;
using RiskManagement.Domain.RiskControlAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskControlCommandHandler(IPositionContext current, IRiskControlRepository repository, IRiskControlService service)
    : ICommandHandlerAsync<CreateRiskControlDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskControlDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskControlDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskControlDto command)
    {
        var item = new RiskControl(current.UserGuid, current.PositionGuid)
        {
            ProcessType = command.ProcessType,
            Comment = command.Comment?.Trim(),
            MasterId = command.MasterId,
            RiskAnalysisId = command.RiskAnalysisId,
            RiskRecordId = command.RiskRecordId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskControlDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskControl(current.UserGuid, current.PositionGuid)
        {
            ProcessType = command.ProcessType,
            Comment = command.Comment?.Trim(),
            MasterId = command.MasterId,
            RiskAnalysisId = command.RiskAnalysisId,
            RiskRecordId = command.RiskRecordId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskControlDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
