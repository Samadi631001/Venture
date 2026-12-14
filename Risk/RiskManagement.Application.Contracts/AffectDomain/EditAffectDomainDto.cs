using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.AffectDomain;
public record EditAffectDomainDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Title,
    int? Score,
    short? VentureType) : ICommand;
