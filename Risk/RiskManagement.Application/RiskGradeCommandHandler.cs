using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskGrade;
using RiskManagement.Domain.RiskGradeAgg;
using RiskManagement.Domain.RiskGradeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskGradeCommandHandler(IPositionContext current, IRiskGradeRepository repository, IRiskGradeService service)
    : ICommandHandlerAsync<CreateRiskGradeDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskGradeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskGradeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskGradeDto command)
    {
        var item = new RiskGrade(current.UserGuid, current.PositionGuid)
        {
            ProbabilityId = command.ProbabilityId,
            RiskSeverityId = command.RiskSeverityId,
            ConsequenceId = command.ConsequenceId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskGradeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskGrade(current.UserGuid, current.PositionGuid)
        {
            ProbabilityId = command.ProbabilityId,
            RiskSeverityId = command.RiskSeverityId,
            ConsequenceId = command.ConsequenceId
        };
        if (!await service.IsValidAsync(candidate, item.Id)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskGradeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
