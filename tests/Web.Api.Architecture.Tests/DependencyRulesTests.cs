using System.Reflection;
using NetArchTest.Rules;
using Web.Api.Core.Domain.Entities;

namespace Web.Api.Architecture.Tests;

public sealed class DependencyRulesTests
{
    private static readonly Assembly CoreAssembly = typeof(Employee).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Web.Api.Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly ApiAssembly = typeof(Program).Assembly;

    [Fact]
    public void Core_ShouldNotDependOnInfrastructureOrApiOrFrameworks()
    {
        var result = Types.InAssembly(CoreAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Web.Api.Infrastructure",
                "Web.Api.Controllers",
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore.Identity",
                "Npgsql")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnApi()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("Web.Api.Controllers", "Web.Api.Models")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }

    [Fact]
    public void Controllers_ShouldNotReferenceIdentityInternalsOrAuthSecrets()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("Web.Api.Controllers")
            .ShouldNot()
            .HaveDependencyOnAny(
                "Web.Api.Infrastructure.Identity",
                "Web.Api.Infrastructure.Data",
                "Web.Api.Infrastructure.Auth.AuthOptions",
                "Web.Api.Infrastructure.Auth.JwtIssuerOptions")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures(result));
    }

    [Fact]
    public void EmployeeAggregate_Properties_ShouldNotHavePublicSetters()
    {
        var publicSetters = typeof(Employee)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.SetMethod is { IsPublic: true } && p.Name is not ("CreatedAtUtc" or "ModifiedAtUtc"))
            .Select(p => p.Name)
            .ToArray();

        Assert.Empty(publicSetters);
    }

    private static string FormatFailures(TestResult result)
        => result.FailingTypeNames is null
            ? "Architecture rule failed."
            : $"Failing types: {string.Join(", ", result.FailingTypeNames)}";
}
