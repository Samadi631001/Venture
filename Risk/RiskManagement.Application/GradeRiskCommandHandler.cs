using Epc.Company.Query;
using RiskManagement.Application.Contracts.GradeRisk;
using RiskManagement.Domain.GradeRiskAgg;
using RiskManagement.Domain.GradeRiskAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class GradeRiskCommandHandler(IPositionContext current, IGradeRiskRepository repository, IGradeRiskService service)
    : ICommandHandlerAsync<CreateGradeRiskDto, Result<Guid>>,
      ICommandHandlerAsync<EditGradeRiskDto, Result<bool>>,
      ICommandHandlerAsync<DeleteGradeRiskDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateGradeRiskDto command)
    {
        var item = new GradeRisk
        {
            PositionGuid = current.PositionGuid,
            ProbabilityFkey = command.ProbabilityFkey,
            ForceRiskFkey = command.ForceRiskFkey,
            ConsequenceFkey = command.ConsequenceFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditGradeRiskDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new GradeRisk
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            ProbabilityFkey = command.ProbabilityFkey,
            ForceRiskFkey = command.ForceRiskFkey,
            ConsequenceFkey = command.ConsequenceFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.ProbabilityFkey = candidate.ProbabilityFkey;
        item.ForceRiskFkey = candidate.ForceRiskFkey;
        item.ConsequenceFkey = candidate.ConsequenceFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteGradeRiskDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
