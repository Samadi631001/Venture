using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoAffect;
using RiskManagement.Domain.DominoAffectAgg;
using RiskManagement.Domain.DominoAffectAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class DominoAffectCommandHandler(IPositionContext current, IDominoAffectRepository repository, IDominoAffectService service)
    : ICommandHandlerAsync<CreateDominoAffectDto, Result<Guid>>,
      ICommandHandlerAsync<EditDominoAffectDto, Result<bool>>,
      ICommandHandlerAsync<DeleteDominoAffectDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateDominoAffectDto command)
    {
        var item = new DominoAffect
        {
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            Score = command.Score,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditDominoAffectDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new DominoAffect
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Title = command.Title?.Trim(),
            Score = command.Score,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Title = candidate.Title;
        item.Score = candidate.Score;
        item.VentureType = candidate.VentureType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteDominoAffectDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
