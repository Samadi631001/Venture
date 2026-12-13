using Epc.Company.Query;
using RiskManagement.Application.Contracts.Probability;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.ProbabilityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ProbabilityCommandHandler(IPositionContext current, IProbabilityRepository repository, IProbabilityService service)
    : ICommandHandlerAsync<CreateProbabilityDto, Result<Guid>>,
      ICommandHandlerAsync<EditProbabilityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteProbabilityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateProbabilityDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || command.Title.Length > 50 ||
            string.IsNullOrWhiteSpace(command.Abbreviation) || command.Abbreviation.Length != 1 ||
            command.LatinDesc?.Length > 50 || command.Comment?.Length > 200)
            return Result<Guid>.Failure(Guid.Empty, "مقادیر وارد شده معتبر نیستند.");
        if (await service.IsDuplicate(command.Abbreviation, 0))
            return Result<Guid>.Failure(Guid.Empty, "مقدار تکراری است.");
        var item = new Probability(current.UserGuid, current.PositionGuid, command.Title, command.Abbreviation, command.LatinDesc, command.Comment);
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditProbabilityDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || command.Title.Length > 50 ||
            string.IsNullOrWhiteSpace(command.Abbreviation) || command.Abbreviation.Length != 1 ||
            command.LatinDesc?.Length > 50 || command.Comment?.Length > 200)
            return Result<bool>.Failure(false, "مقادیر وارد شده معتبر نیستند.");
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        if (await service.IsDuplicate(command.Abbreviation, item.Id))
            return Result<bool>.Failure(false, "مقدار تکراری است.");
        item.Edit(current.UserGuid, command.Title, command.Abbreviation, command.LatinDesc, command.Comment);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteProbabilityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        if (service.HasHistory(item)) return Result<bool>.Failure(false, "به دلیل وجود سابقه امکان حذف وجود ندارد.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
