using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControli;
using RiskManagement.Domain.VentureControliAgg;
using RiskManagement.Domain.VentureControliAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureControliCommandHandler(IPositionContext current, IVentureControliRepository repository, IVentureControliService service)
    : ICommandHandlerAsync<CreateVentureControliDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureControliDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureControliDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureControliDto command)
    {
        var item = new VentureControli
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            Desc = command.Desc?.Trim(),
            Comment = command.Comment?.Trim(),
            VentureControliStateFkey = command.VentureControliStateFkey,
            Number = command.Number?.Trim(),
            VentureControliStateDesc = command.VentureControliStateDesc?.Trim(),
            CreationDate = command.CreationDate?.Trim(),
            VentureControliTypeFkey = command.VentureControliTypeFkey,
            VentureRelationList = command.VentureRelationList?.Trim(),
            DuplicatedFkey = command.DuplicatedFkey,
            DateAction = command.DateAction?.Trim(),
            TblFormsId = command.TblFormsId,
            LeadUnitGuid = command.LeadUnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureControliDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureControli
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            Desc = command.Desc?.Trim(),
            Comment = command.Comment?.Trim(),
            VentureControliStateFkey = command.VentureControliStateFkey,
            Number = command.Number?.Trim(),
            VentureControliStateDesc = command.VentureControliStateDesc?.Trim(),
            CreationDate = command.CreationDate?.Trim(),
            VentureControliTypeFkey = command.VentureControliTypeFkey,
            VentureRelationList = command.VentureRelationList?.Trim(),
            DuplicatedFkey = command.DuplicatedFkey,
            DateAction = command.DateAction?.Trim(),
            TblFormsId = command.TblFormsId,
            LeadUnitGuid = command.LeadUnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.VentureFkey = candidate.VentureFkey;
        item.Desc = candidate.Desc;
        item.Comment = candidate.Comment;
        item.VentureControliStateFkey = candidate.VentureControliStateFkey;
        item.Number = candidate.Number;
        item.VentureControliStateDesc = candidate.VentureControliStateDesc;
        item.CreationDate = candidate.CreationDate;
        item.VentureControliTypeFkey = candidate.VentureControliTypeFkey;
        item.VentureRelationList = candidate.VentureRelationList;
        item.DuplicatedFkey = candidate.DuplicatedFkey;
        item.DateAction = candidate.DateAction;
        item.TblFormsId = candidate.TblFormsId;
        item.LeadUnitGuid = candidate.LeadUnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureControliDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
