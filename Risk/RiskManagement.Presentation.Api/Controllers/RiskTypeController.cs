using Microsoft.AspNetCore.Mvc;
namespace RiskManagement;
[ApiController, Route("api/[controller]")]
public class RiskTypeController(IUserManagement directory, ActingIdentityResolver resolver,
    IRiskTypeQueryFacade query, IRiskTypeCommandFacade command) : PositionControllerBase(resolver)
{
    [HttpGet("positions")]
    public async Task<IActionResult> Positions(CancellationToken ct) =>
        Subject == Guid.Empty || Active == Guid.Empty ? Forbid() : Ok(await directory.Positions(Subject, Active, ct));

    [HttpGet("units")]
    public async Task<IActionResult> Units(CancellationToken ct) =>
        await Check(Permissions.Read, ct) is Guid ? Ok(await directory.Units(ct)) : Forbid();

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) =>
        await Check(Permissions.Read, ct) is Guid p ? Ok(await query.List(p,ct)) : Forbid();

    [HttpPost]
    public async Task<IActionResult> Save(RiskType item,CancellationToken ct)
    {
        if (await Check(Permissions.Write,ct) is not Guid p) return Forbid();
        if (!(await directory.Units(ct)).Any(u => u.Guid == item.UnitGuid)) return BadRequest();
        try { return await command.Save(p,item,ct) is int id ? Ok(id) : Conflict(); }
        catch (ArgumentException) { return BadRequest(); }
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id,[FromQuery] long revision,CancellationToken ct)
    {
        if (await Check(Permissions.Delete,ct) is not Guid p) return Forbid();
        if (revision < 1) return BadRequest();
        return await command.Delete(p,id,revision,ct) ? NoContent() : Conflict();
    }
}
