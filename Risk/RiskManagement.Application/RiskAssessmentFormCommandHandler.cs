using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAssessmentForm;
using RiskManagement.Domain.RiskAssessmentFormAgg;
using RiskManagement.Domain.RiskAssessmentFormAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskAssessmentFormCommandHandler(IPositionContext current, IRiskAssessmentFormRepository repository, IRiskAssessmentFormService service)
    : ICommandHandlerAsync<CreateRiskAssessmentFormDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskAssessmentFormDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskAssessmentFormDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskAssessmentFormDto command)
    {
        var item = new RiskAssessmentForm(current.UserGuid, current.PositionGuid)
        {
            Name = command.Name?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskAssessmentFormDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskAssessmentForm(current.UserGuid, current.PositionGuid)
        {
            Name = command.Name?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskAssessmentFormDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
