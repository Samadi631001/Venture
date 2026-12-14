using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RelationOfficeVenture;
public record EditRelationOfficeVentureDto(
    Guid Guid,
    long Revision,
    [Required] int? RelationPersVentureFkey,
    [Required] Guid? UnitGuid) : ICommand;
