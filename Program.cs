using Azure.Identity;
using DotnetApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Load secrets from Azure Key Vault when a vault name is configured.
var vaultName = builder.Configuration["KeyVaultName"];
if (!string.IsNullOrEmpty(vaultName))
{
    var vaultUri = new Uri($"https://{vaultName}.vault.azure.net/");
    builder.Configuration.AddAzureKeyVault(vaultUri, new DefaultAzureCredential());
}

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();

var app = builder.Build();

// Swagger test page, on your machine only.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
