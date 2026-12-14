using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessment;
using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using RiskManagement.Domain.EnvironmentalAssessmentAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalAssessmentCommandHandler(IPositionContext current, IEnvironmentalAssessmentRepository repository, IEnvironmentalAssessmentService service)
    : ICommandHandlerAsync<CreateEnvironmentalAssessmentDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalAssessmentDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalAssessmentDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalAssessmentDto command)
    {
        var item = new EnvironmentalAssessment(current.UserGuid, current.PositionGuid)
        {
            Date = command.Date?.Trim(),
            Year = command.Year,
            ProcessLevelId = command.ProcessLevelId,
            ProcessType = command.ProcessType,
            SendType = command.SendType,
            FormNumber = command.FormNumber?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalAssessmentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalAssessment(current.UserGuid, current.PositionGuid)
        {
            Date = command.Date?.Trim(),
            Year = command.Year,
            ProcessLevelId = command.ProcessLevelId,
            ProcessType = command.ProcessType,
            SendType = command.SendType,
            FormNumber = command.FormNumber?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalAssessmentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
