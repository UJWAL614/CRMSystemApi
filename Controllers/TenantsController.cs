using DotnetApi.Data;
using DotnetApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotnetApi.Controllers;

[ApiController]
[Route("api/tenants")]
public class TenantsController(ITenantRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Tenant>>> GetAll(CancellationToken ct) =>
        Ok(await repository.GetAllAsync(ct));
}
