using Microsoft.Extensions.Configuration.Json;
using Web.Api;
using Web.Api.Core;
using Web.Api.Infrastructure;
using Web.Api.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

// Insert seed defaults at lowest precedence so appsettings, user secrets, env vars, and test overrides win.
builder.Configuration.Sources.Insert(0, new JsonConfigurationSource
{
    FileProvider = builder.Environment.ContentRootFileProvider,
    Path = "identity-seed.json",
    Optional = false,
    ReloadOnChange = true
});

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>(optional: true);
}

builder.Services
    .AddCore()
    .AddInfrastructure(builder.Configuration, builder.Environment)
    .AddPresentation(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Domain-Driven JWT Auth API v1"));
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors(Web.Api.DependencyInjection.CorsPolicyName);
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (app.Configuration.GetValue("IdentitySeed:RunOnStartup", true))
{
    await app.Services.SeedIdentityAsync();
}

await app.RunAsync();

/// <summary>
/// Entry point marker type exposed for <c>WebApplicationFactory&lt;Program&gt;</c> integration tests.
/// </summary>
public partial class Program;
