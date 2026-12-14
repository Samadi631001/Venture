using Epc.Company.Query;
using RiskManagement.Application.Contracts.TblConvertRisk;
using RiskManagement.Domain.TblConvertRiskAgg;
using RiskManagement.Domain.TblConvertRiskAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class TblConvertRiskCommandHandler(IPositionContext current, ITblConvertRiskRepository repository, ITblConvertRiskService service)
    : ICommandHandlerAsync<CreateTblConvertRiskDto, Result<Guid>>,
      ICommandHandlerAsync<EditTblConvertRiskDto, Result<bool>>,
      ICommandHandlerAsync<DeleteTblConvertRiskDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateTblConvertRiskDto command)
    {
        var item = new TblConvertRisk
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Type = command.Type?.Trim(),
            Description = command.Description?.Trim(),
            Probability = command.Probability?.Trim(),
            Consequence = command.Consequence?.Trim(),
            RiskActions = command.RiskActions?.Trim(),
            RiskHdrFkey = command.RiskHdrFkey,
            Comment = command.Comment?.Trim(),
            RiskActionsPerior = command.RiskActionsPerior?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditTblConvertRiskDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new TblConvertRisk
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Type = command.Type?.Trim(),
            Description = command.Description?.Trim(),
            Probability = command.Probability?.Trim(),
            Consequence = command.Consequence?.Trim(),
            RiskActions = command.RiskActions?.Trim(),
            RiskHdrFkey = command.RiskHdrFkey,
            Comment = command.Comment?.Trim(),
            RiskActionsPerior = command.RiskActionsPerior?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Type = candidate.Type;
        item.Description = candidate.Description;
        item.Probability = candidate.Probability;
        item.Consequence = candidate.Consequence;
        item.RiskActions = candidate.RiskActions;
        item.RiskHdrFkey = candidate.RiskHdrFkey;
        item.Comment = candidate.Comment;
        item.RiskActionsPerior = candidate.RiskActionsPerior;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteTblConvertRiskDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
