using Web.Api;
using Web.Api.Core;
using Web.Api.Infrastructure;
using Web.Api.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("identity-seed.json", optional: false, reloadOnChange: true);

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

if (builder.Configuration.GetValue("IdentitySeed:RunOnStartup", true))
{
    await app.Services.SeedIdentityAsync();
}

await app.RunAsync();

/// <summary>
/// Entry point marker type exposed for <c>WebApplicationFactory&lt;Program&gt;</c> integration tests.
/// </summary>
public partial class Program;
