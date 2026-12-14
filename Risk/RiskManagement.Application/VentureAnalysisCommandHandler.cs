using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAnalysis;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureAnalysisAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureAnalysisCommandHandler(IPositionContext current, IVentureAnalysisRepository repository, IVentureAnalysisService service)
    : ICommandHandlerAsync<CreateVentureAnalysisDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureAnalysisDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureAnalysisDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureAnalysisDto command)
    {
        var item = new VentureAnalysis
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            CreationDate = command.CreationDate?.Trim(),
            TblProbabilityFkey = command.TblProbabilityFkey,
            IntensityFkey = command.IntensityFkey,
            CompatibilityFkey = command.CompatibilityFkey,
            ComplexityFkey = command.ComplexityFkey,
            ImediacyFkey = command.ImediacyFkey,
            DuranceFkey = command.DuranceFkey,
            ImpactFkey = command.ImpactFkey,
            VenturePeriodFkey = command.VenturePeriodFkey,
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            TypeSend = command.TypeSend,
            AffectDomainId = command.AffectDomainId,
            DominoAffectId = command.DominoAffectId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureAnalysisDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureAnalysis
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            VentureFkey = command.VentureFkey,
            CreationDate = command.CreationDate?.Trim(),
            TblProbabilityFkey = command.TblProbabilityFkey,
            IntensityFkey = command.IntensityFkey,
            CompatibilityFkey = command.CompatibilityFkey,
            ComplexityFkey = command.ComplexityFkey,
            ImediacyFkey = command.ImediacyFkey,
            DuranceFkey = command.DuranceFkey,
            ImpactFkey = command.ImpactFkey,
            VenturePeriodFkey = command.VenturePeriodFkey,
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            TypeSend = command.TypeSend,
            AffectDomainId = command.AffectDomainId,
            DominoAffectId = command.DominoAffectId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.VentureFkey = candidate.VentureFkey;
        item.CreationDate = candidate.CreationDate;
        item.TblProbabilityFkey = candidate.TblProbabilityFkey;
        item.IntensityFkey = candidate.IntensityFkey;
        item.CompatibilityFkey = candidate.CompatibilityFkey;
        item.ComplexityFkey = candidate.ComplexityFkey;
        item.ImediacyFkey = candidate.ImediacyFkey;
        item.DuranceFkey = candidate.DuranceFkey;
        item.ImpactFkey = candidate.ImpactFkey;
        item.VenturePeriodFkey = candidate.VenturePeriodFkey;
        item.FlwProcessBoxFkey = candidate.FlwProcessBoxFkey;
        item.ProcessDorehHdrFkey = candidate.ProcessDorehHdrFkey;
        item.TypeSend = candidate.TypeSend;
        item.AffectDomainId = candidate.AffectDomainId;
        item.DominoAffectId = candidate.DominoAffectId;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureAnalysisDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
