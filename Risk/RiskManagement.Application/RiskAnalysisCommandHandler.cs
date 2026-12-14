using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAnalysis;
using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskAnalysisCommandHandler(IPositionContext current, IRiskAnalysisRepository repository, IRiskAnalysisService service, Domain.RiskAnalysisLogAgg.IRiskAnalysisLogRepository history)
    : ICommandHandlerAsync<CreateRiskAnalysisDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskAnalysisDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskAnalysisDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskAnalysisDto command)
    {
        var item = new RiskAnalysis(current.UserGuid, current.PositionGuid)
        {
            Date = command.Date?.Trim(),
            Number = command.Number?.Trim(),
            RiskRecordId = command.RiskRecordId,
            ConsequenceId = command.ConsequenceId,
            ProbabilityId = command.ProbabilityId,
            ApproachIds = command.ApproachIds?.Trim(),
            ProcessStepId = command.ProcessStepId,
            ProcessPeriodId = command.ProcessPeriodId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskAnalysisDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskAnalysis(current.UserGuid, current.PositionGuid)
        {
            Date = command.Date?.Trim(),
            Number = command.Number?.Trim(),
            RiskRecordId = command.RiskRecordId,
            ConsequenceId = command.ConsequenceId,
            ProbabilityId = command.ProbabilityId,
            ApproachIds = command.ApproachIds?.Trim(),
            ProcessStepId = command.ProcessStepId,
            ProcessPeriodId = command.ProcessPeriodId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        await history.CreateAsync(new Domain.RiskAnalysisLogAgg.RiskAnalysisLog(current.UserGuid, current.PositionGuid)
        {
            RiskAnalysisId = item.Id, RiskRecordId = item.RiskRecordId,
            Date = DateTime.Now.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.GetCultureInfo("fa-IR")),
            PreviousAnalysisDate = item.Date, NewAnalysisDate = candidate.Date,
            ConsequenceBeforeId = item.ConsequenceId, ConsequenceAfterId = candidate.ConsequenceId,
            ProbabilityBeforeId = item.ProbabilityId, PreviousApproachIds = item.ApproachIds,
            NewApproachIds = candidate.ApproachIds, ProcessStepId = item.ProcessStepId,
            ProcessPeriodId = item.ProcessPeriodId
        });
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskAnalysisDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
