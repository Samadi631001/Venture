using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateOffice;
using RiskManagement.Domain.EnvTemplateOfficeAgg;
using RiskManagement.Domain.EnvTemplateOfficeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvTemplateOfficeCommandHandler(IPositionContext current, IEnvTemplateOfficeRepository repository, IEnvTemplateOfficeService service)
    : ICommandHandlerAsync<CreateEnvTemplateOfficeDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvTemplateOfficeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvTemplateOfficeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvTemplateOfficeDto command)
    {
        var item = new EnvTemplateOffice
        {
            PositionGuid = current.PositionGuid,
            Ptype = command.Ptype,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvTemplateOfficeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvTemplateOffice
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Ptype = command.Ptype,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Ptype = candidate.Ptype;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvTemplateOfficeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
