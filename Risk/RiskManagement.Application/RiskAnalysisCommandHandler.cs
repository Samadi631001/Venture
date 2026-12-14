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
        var item = new RiskAnalysis
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            No = command.No?.Trim(),
            RiskMainFkey = command.RiskMainFkey,
            ConsequenceFkey = command.ConsequenceFkey,
            ProbabilityFkey = command.ProbabilityFkey,
            ApproachListFkey = command.ApproachListFkey?.Trim(),
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskAnalysisDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskAnalysis
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            No = command.No?.Trim(),
            RiskMainFkey = command.RiskMainFkey,
            ConsequenceFkey = command.ConsequenceFkey,
            ProbabilityFkey = command.ProbabilityFkey,
            ApproachListFkey = command.ApproachListFkey?.Trim(),
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        await history.CreateAsync(new Domain.RiskAnalysisLogAgg.RiskAnalysisLog
        {
            PositionGuid = current.PositionGuid, CreatedByUserGuid = current.UserGuid,
            RiskAnalizeFkey = item.Id, RiskMainFkey = item.RiskMainFkey,
            Date = DateTime.Now.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.GetCultureInfo("fa-IR")),
            RiskAnalizeBeforeDate = item.Date, RiskAnalizeAfterDate = candidate.Date,
            ConsequenceBeforeFkey = item.ConsequenceFkey, ConsequenceAfterFkey = candidate.ConsequenceFkey,
            ProbabilityBeforeFkey = item.ProbabilityFkey, ApproachBeforeListFkey = item.ApproachListFkey,
            ApproachAfterListFkey = candidate.ApproachListFkey, FlwProcessBoxFkey = item.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = item.ProcessDorehHdrFkey
        });
        item.Date = candidate.Date;
        item.No = candidate.No;
        item.RiskMainFkey = candidate.RiskMainFkey;
        item.ConsequenceFkey = candidate.ConsequenceFkey;
        item.ProbabilityFkey = candidate.ProbabilityFkey;
        item.ApproachListFkey = candidate.ApproachListFkey;
        item.FlwProcessBoxFkey = candidate.FlwProcessBoxFkey;
        item.ProcessDorehHdrFkey = candidate.ProcessDorehHdrFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskAnalysisDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
