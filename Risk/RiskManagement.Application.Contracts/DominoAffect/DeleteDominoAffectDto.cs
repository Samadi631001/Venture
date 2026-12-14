using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DominoAffect;
public record DeleteDominoAffectDto(
    Guid Guid, long Revision) : ICommand;
