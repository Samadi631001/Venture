using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskDetail;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskDetailAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskDetailCommandHandler(IPositionContext current, IRiskDetailRepository repository, IRiskDetailService service)
    : ICommandHandlerAsync<CreateRiskDetailDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskDetailDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskDetailDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskDetailDto command)
    {
        var item = new RiskDetail(current.UserGuid, current.PositionGuid)
        {
            RiskHeaderId = command.RiskHeaderId,
            Description = command.Description?.Trim(),
            RiskTypeId = command.RiskTypeId,
            ConsequenceId = command.ConsequenceId,
            ProbabilityId = command.ProbabilityId,
            ExternalFormId = command.ExternalFormId,
            AmelType = command.AmelType,
            ApproachIds = command.ApproachIds?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskDetailDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskDetail(current.UserGuid, current.PositionGuid)
        {
            RiskHeaderId = command.RiskHeaderId,
            Description = command.Description?.Trim(),
            RiskTypeId = command.RiskTypeId,
            ConsequenceId = command.ConsequenceId,
            ProbabilityId = command.ProbabilityId,
            ExternalFormId = command.ExternalFormId,
            AmelType = command.AmelType,
            ApproachIds = command.ApproachIds?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskDetailDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
