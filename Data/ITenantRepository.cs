using DotnetApi.Models;

namespace DotnetApi.Data;

public interface ITenantRepository
{
    Task<IReadOnlyList<Tenant>> GetAllAsync(CancellationToken ct);
}
