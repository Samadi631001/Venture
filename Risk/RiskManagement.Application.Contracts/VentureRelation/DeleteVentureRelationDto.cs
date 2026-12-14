using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureRelation;
public record DeleteVentureRelationDto(
    Guid Guid, long Revision) : ICommand;
