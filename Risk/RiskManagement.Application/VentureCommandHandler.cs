using Epc.Company.Query;
using RiskManagement.Application.Contracts.Venture;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureCommandHandler(IPositionContext current, IVentureRepository repository, IVentureService service)
    : ICommandHandlerAsync<CreateVentureDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureDto command)
    {
        var item = new Venture
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            RiskTypeInsideFkey = command.RiskTypeInsideFkey,
            FormNumber = command.FormNumber?.Trim(),
            Vtype = command.Vtype,
            Descript = command.Descript?.Trim(),
            VentureIdentity = command.VentureIdentity,
            CreationDate = command.CreationDate?.Trim(),
            DateWrite = command.DateWrite?.Trim(),
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            ImpactFkey = command.ImpactFkey,
            TypeSend = command.TypeSend,
            PeriodFkey = command.PeriodFkey,
            VentureResponseFkey = command.VentureResponseFkey,
            TopReport = command.TopReport,
            ManageChangeNo = command.ManageChangeNo?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Venture
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            RiskTypeInsideFkey = command.RiskTypeInsideFkey,
            FormNumber = command.FormNumber?.Trim(),
            Vtype = command.Vtype,
            Descript = command.Descript?.Trim(),
            VentureIdentity = command.VentureIdentity,
            CreationDate = command.CreationDate?.Trim(),
            DateWrite = command.DateWrite?.Trim(),
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            ImpactFkey = command.ImpactFkey,
            TypeSend = command.TypeSend,
            PeriodFkey = command.PeriodFkey,
            VentureResponseFkey = command.VentureResponseFkey,
            TopReport = command.TopReport,
            ManageChangeNo = command.ManageChangeNo?.Trim(),
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.RiskTypeInsideFkey = candidate.RiskTypeInsideFkey;
        item.FormNumber = candidate.FormNumber;
        item.Vtype = candidate.Vtype;
        item.Descript = candidate.Descript;
        item.VentureIdentity = candidate.VentureIdentity;
        item.CreationDate = candidate.CreationDate;
        item.DateWrite = candidate.DateWrite;
        item.FlwProcessBoxFkey = candidate.FlwProcessBoxFkey;
        item.ProcessDorehHdrFkey = candidate.ProcessDorehHdrFkey;
        item.ImpactFkey = candidate.ImpactFkey;
        item.TypeSend = candidate.TypeSend;
        item.PeriodFkey = candidate.PeriodFkey;
        item.VentureResponseFkey = candidate.VentureResponseFkey;
        item.TopReport = candidate.TopReport;
        item.ManageChangeNo = candidate.ManageChangeNo;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
