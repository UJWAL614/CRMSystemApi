namespace DotnetApi.Models;

public record Tenant(Guid TenantId, string Name, string Status, DateTime CreatedAt);
