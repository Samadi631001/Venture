using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RelationPersVenture;
public record DeleteRelationPersVentureDto(
    Guid Guid, long Revision) : ICommand;
