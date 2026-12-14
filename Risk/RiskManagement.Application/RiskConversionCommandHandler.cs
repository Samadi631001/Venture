using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskConversion;
using RiskManagement.Domain.RiskConversionAgg;
using RiskManagement.Domain.RiskConversionAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskConversionCommandHandler(IPositionContext current, IRiskConversionRepository repository, IRiskConversionService service)
    : ICommandHandlerAsync<CreateRiskConversionDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskConversionDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskConversionDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskConversionDto command)
    {
        var item = new RiskConversion(current.UserGuid, current.PositionGuid)
        {
            Type = command.Type?.Trim(),
            Description = command.Description?.Trim(),
            Probability = command.Probability?.Trim(),
            Consequence = command.Consequence?.Trim(),
            MitigationActions = command.MitigationActions?.Trim(),
            RiskHeaderId = command.RiskHeaderId,
            Comment = command.Comment?.Trim(),
            PriorMitigationActions = command.PriorMitigationActions?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskConversionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskConversion(current.UserGuid, current.PositionGuid)
        {
            Type = command.Type?.Trim(),
            Description = command.Description?.Trim(),
            Probability = command.Probability?.Trim(),
            Consequence = command.Consequence?.Trim(),
            MitigationActions = command.MitigationActions?.Trim(),
            RiskHeaderId = command.RiskHeaderId,
            Comment = command.Comment?.Trim(),
            PriorMitigationActions = command.PriorMitigationActions?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskConversionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
