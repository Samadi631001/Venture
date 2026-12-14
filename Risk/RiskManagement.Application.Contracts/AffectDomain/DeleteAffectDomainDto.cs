using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.AffectDomain;
public record DeleteAffectDomainDto(
    Guid Guid, long Revision) : ICommand;
