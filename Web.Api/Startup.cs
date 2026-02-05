using Microsoft.AspNetCore.Diagnostics;
using System.Net;
using Web.Api.Core;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api;

public class Startup
{
    private readonly IConfiguration _configuration;

    public Startup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {   
        services.AddCore();
        services.AddInfrastructure(_configuration);
        services.AddPresentation(_configuration);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();

            app.UseSwagger();
            app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "Web.Api v1"));
        };

        app.UseExceptionHandler(b => b.Run(async context =>
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.Headers.Append("Access-Control-Allow-Origin", "*");

            var error = context.Features.Get<IExceptionHandlerFeature>();
            if (error != null)
            {
                context.Response.AddApplicationError(error.Error.Message);
                await context.Response.WriteAsync(error.Error.Message).ConfigureAwait(false);
            }
        }));

        app.UseHsts();

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors("AllowedOrigins");
        
        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
}
