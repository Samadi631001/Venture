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
        var item = new RiskDetail
        {
            PositionGuid = current.PositionGuid,
            RiskHdrFkey = command.RiskHdrFkey,
            Desc = command.Desc?.Trim(),
            RiskTypeFkey = command.RiskTypeFkey,
            ConsequenceFkey = command.ConsequenceFkey,
            ProbabilityFkey = command.ProbabilityFkey,
            FormOuterFkey = command.FormOuterFkey,
            AmelType = command.AmelType,
            ApproachListFkey = command.ApproachListFkey?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskDetailDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskDetail
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            RiskHdrFkey = command.RiskHdrFkey,
            Desc = command.Desc?.Trim(),
            RiskTypeFkey = command.RiskTypeFkey,
            ConsequenceFkey = command.ConsequenceFkey,
            ProbabilityFkey = command.ProbabilityFkey,
            FormOuterFkey = command.FormOuterFkey,
            AmelType = command.AmelType,
            ApproachListFkey = command.ApproachListFkey?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.RiskHdrFkey = candidate.RiskHdrFkey;
        item.Desc = candidate.Desc;
        item.RiskTypeFkey = candidate.RiskTypeFkey;
        item.ConsequenceFkey = candidate.ConsequenceFkey;
        item.ProbabilityFkey = candidate.ProbabilityFkey;
        item.FormOuterFkey = candidate.FormOuterFkey;
        item.AmelType = candidate.AmelType;
        item.ApproachListFkey = candidate.ApproachListFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskDetailDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
