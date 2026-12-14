using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsHeader;
using RiskManagement.Domain.JobHazardsHeaderAgg;
using RiskManagement.Domain.JobHazardsHeaderAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardsHeaderCommandHandler(IPositionContext current, IJobHazardsHeaderRepository repository, IJobHazardsHeaderService service)
    : ICommandHandlerAsync<CreateJobHazardsHeaderDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardsHeaderDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardsHeaderDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardsHeaderDto command)
    {
        var item = new JobHazardsHeader
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            CreationDate = command.CreationDate?.Trim(),
            Title = command.Title?.Trim(),
            HazarsTypeId = command.HazarsTypeId,
            FormNumber = command.FormNumber,
            FormDate = command.FormDate?.Trim(),
            ProcessDorehHdrId = command.ProcessDorehHdrId,
            FlwProcBoxId = command.FlwProcBoxId,
            NormalType = command.NormalType,
            TypeSend = command.TypeSend,
            JobHazardsPeriodId = command.JobHazardsPeriodId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardsHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazardsHeader
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            CreationDate = command.CreationDate?.Trim(),
            Title = command.Title?.Trim(),
            HazarsTypeId = command.HazarsTypeId,
            FormNumber = command.FormNumber,
            FormDate = command.FormDate?.Trim(),
            ProcessDorehHdrId = command.ProcessDorehHdrId,
            FlwProcBoxId = command.FlwProcBoxId,
            NormalType = command.NormalType,
            TypeSend = command.TypeSend,
            JobHazardsPeriodId = command.JobHazardsPeriodId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.CreationDate = candidate.CreationDate;
        item.Title = candidate.Title;
        item.HazarsTypeId = candidate.HazarsTypeId;
        item.FormNumber = candidate.FormNumber;
        item.FormDate = candidate.FormDate;
        item.ProcessDorehHdrId = candidate.ProcessDorehHdrId;
        item.FlwProcBoxId = candidate.FlwProcBoxId;
        item.NormalType = candidate.NormalType;
        item.TypeSend = candidate.TypeSend;
        item.JobHazardsPeriodId = candidate.JobHazardsPeriodId;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardsHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
