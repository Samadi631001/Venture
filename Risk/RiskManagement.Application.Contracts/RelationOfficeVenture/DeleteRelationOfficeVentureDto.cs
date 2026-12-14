using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RelationOfficeVenture;
public record DeleteRelationOfficeVentureDto(
    Guid Guid, long Revision) : ICommand;
