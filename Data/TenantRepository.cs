using DotnetApi.Models;
using Microsoft.Data.SqlClient;

namespace DotnetApi.Data;

public class TenantRepository(IConfiguration configuration) : ITenantRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("CrmDb")
        ?? throw new InvalidOperationException("Connection string 'CrmDb' is missing.");

    public async Task<IReadOnlyList<Tenant>> GetAllAsync(CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new SqlCommand(
            "SELECT TenantId, Name, Status, CreatedAt FROM dbo.Tenant ORDER BY Name", connection);
        await using var reader = await command.ExecuteReaderAsync(ct);

        var tenants = new List<Tenant>();
        while (await reader.ReadAsync(ct))
        {
            tenants.Add(new Tenant(
                reader.GetGuid(0),
                reader.GetString(1),
                reader.GetString(2),
                // CreatedAt is stored as UTC; mark it so the JSON ends with "Z".
                DateTime.SpecifyKind(reader.GetDateTime(3), DateTimeKind.Utc)));
        }

        return tenants;
    }
}
