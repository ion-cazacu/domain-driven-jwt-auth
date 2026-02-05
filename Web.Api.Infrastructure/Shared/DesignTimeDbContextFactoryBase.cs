using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using Web.Api.Infrastructure.Data;

namespace Web.Api.Infrastructure.Shared;

public abstract class DesignTimeDbContextFactoryBase<TContext> : IDesignTimeDbContextFactory<TContext> where TContext : DbContext
{
	public TContext CreateDbContext(string[] args)
	{
		return Create(Directory.GetCurrentDirectory(), Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
	}

	protected abstract TContext CreateNewInstance(DbContextOptions<TContext> options);

	public TContext Create()
	{
		var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
		var basePath = AppContext.BaseDirectory;
		return Create(basePath, environmentName);
	}

	private TContext Create(string basePath, string environmentName)
	{
        var config = new ConfigurationBuilder()
			.SetBasePath(basePath)
			.AddJsonFile("appsettings.json", optional: true)
			.AddJsonFile($"appsettings.{environmentName}.json", optional: true)
			.AddUserSecrets<AppDbContextFactory>()
			.AddEnvironmentVariables()
			.Build();

		var connectionString = config.GetConnectionString("DefaultConnection");

		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new InvalidOperationException("Could not find a connection string named 'DefaultConnection'.");
		}

		return Create(connectionString);
	}

	private TContext Create(string connectionString)
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			throw new ArgumentNullException($"{nameof(connectionString)} is null or empty.");
		}

		var optionsBuilder = new DbContextOptionsBuilder<TContext>();

		Console.WriteLine("DesignTimeDbContextFactory.Create(string): Connection string: {0}", connectionString);

		optionsBuilder.UseNpgsql(connectionString);

		var options = optionsBuilder.Options;

		return CreateNewInstance(options);
	}
}
