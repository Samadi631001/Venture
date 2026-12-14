using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControli;
public record EditVentureControliDto(
    Guid Guid,
    long Revision,
    [Required] int? VentureFkey,
    [MaxLength(200)] string? Desc,
    [MaxLength(2000)] string? Comment,
    int? VentureControliStateFkey,
    [MaxLength(20)] string? Number,
    [MaxLength(300)] string? VentureControliStateDesc,
    [MaxLength(10)] string? CreationDate,
    int? VentureControliTypeFkey,
    [MaxLength(300)] string? VentureRelationList,
    int? DuplicatedFkey,
    [MaxLength(10)] string? DateAction,
    int? TblFormsId,
    Guid? LeadUnitGuid) : ICommand;
