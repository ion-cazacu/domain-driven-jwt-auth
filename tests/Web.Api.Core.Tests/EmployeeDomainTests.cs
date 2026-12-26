using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.Events;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Dtos;

namespace Web.Api.Core.Tests;

public sealed class EmployeeDomainTests
{
    [Fact]
    public void EmployeeId_New_ReturnsNonEmptyVersion7Guid()
    {
        var id = EmployeeId.New();

        Assert.False(id.IsEmpty);
        Assert.Equal(7, id.Value.Version);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void EmployeeId_Parse_WithInvalidValue_ReturnsValidationError(string? raw)
    {
        var result = EmployeeId.Parse(raw);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public void PersonName_Create_TrimsWhitespace()
    {
        var result = PersonName.Create("  Alice  ", "  Smith  ");

        Assert.True(result.IsSuccess);
        Assert.Equal("Alice", result.Value.FirstName);
        Assert.Equal("Smith", result.Value.LastName);
        Assert.Equal("Alice Smith", result.Value.FullName);
    }

    [Fact]
    public void PersonName_Create_WhenExceedsMaxLength_ReturnsValidationError()
    {
        var tooLong = new string('a', PersonName.FirstNameMaxLength + 1);

        var result = PersonName.Create(tooLong, "Smith");

        Assert.True(result.IsFailure);
        Assert.Equal("employee.first_name_too_long", result.Error.Code);
    }

    [Fact]
    public void Employee_Create_WithEmptyUserId_ReturnsValidationError()
    {
        var name = PersonName.Create("Alice", "Smith").Value;

        var result = Employee.Create(Guid.Empty, name, DateTimeOffset.UtcNow);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public void Employee_Create_RaisesEmployeeCreatedDomainEvent()
    {
        var now = DateTimeOffset.UtcNow;
        var userId = Guid.NewGuid();
        var name = PersonName.Create("Alice", "Smith").Value;

        var result = Employee.Create(userId, name, now);

        Assert.True(result.IsSuccess);
        var employee = result.Value;
        Assert.False(employee.Id.IsEmpty);
        Assert.Equal(userId, employee.UserId);
        var domainEvent = Assert.Single(employee.DomainEvents);
        var created = Assert.IsType<EmployeeCreatedDomainEvent>(domainEvent);
        Assert.Equal(employee.Id, created.EmployeeId);
        Assert.Equal(userId, created.UserId);
        Assert.Equal(now, created.OccurredAtUtc);
    }

    [Fact]
    public void Employee_UpdateName_ChangesName()
    {
        var employee = Employee.Create(
            Guid.NewGuid(),
            PersonName.Create("Alice", "Smith").Value,
            DateTimeOffset.UtcNow).Value;

        var updatedName = PersonName.Create("Alice", "Johnson").Value;
        employee.UpdateName(updatedName);

        Assert.Equal("Alice Johnson", employee.Name.FullName);
    }
}
