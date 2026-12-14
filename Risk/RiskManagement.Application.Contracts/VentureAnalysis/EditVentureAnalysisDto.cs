using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureAnalysis;
public record EditVentureAnalysisDto(
    Guid Guid,
    long Revision,
    [Required] int? VentureFkey,
    [MaxLength(10)] string? CreationDate,
    int? TblProbabilityFkey,
    int? IntensityFkey,
    int? CompatibilityFkey,
    int? ComplexityFkey,
    int? ImediacyFkey,
    int? DuranceFkey,
    int? ImpactFkey,
    int? VenturePeriodFkey,
    int? FlwProcessBoxFkey,
    int? ProcessDorehHdrFkey,
    short? TypeSend,
    int? AffectDomainId,
    int? DominoAffectId) : ICommand;
