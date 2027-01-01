using Azure.Identity;
using DotnetApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Load secrets from Azure Key Vault on deployed environments only.
// Local development uses the settings in appsettings.Development.json.
var vaultName = builder.Configuration["KeyVaultName"];
if (!builder.Environment.IsDevelopment() && !string.IsNullOrEmpty(vaultName))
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
