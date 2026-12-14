using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RelationOfficeVenture;
public record CreateRelationOfficeVentureDto(
    [Required] int? RelationPersVentureFkey,
    [Required] Guid? UnitGuid) : ICommand;
