using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Web.Api.Core.Constants;
using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.UseCases;

namespace Web.Api.Core.Tests;

public sealed class EmployeeUseCaseTests
{
    private readonly Mock<IIdentityManager> _identityManager = new();
    private readonly Mock<IEmployeeRepository> _employeeRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly TimeProvider _timeProvider = TimeProvider.System;

    [Fact]
    public async Task CreateEmployee_ValidRequest_CreatesUserEmployeeAndClaims()
    {
        var userId = Guid.NewGuid();
        _identityManager
            .Setup(x => x.ValidateRolesExistAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        _identityManager
            .Setup(x => x.CreateUserAsync("alice@example.com", "Strong!Pass123", It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(userId);
        _identityManager
            .Setup(x => x.AddUserClaimsAsync(userId, It.IsAny<IReadOnlyDictionary<string, string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        _unitOfWork
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var useCase = new EmployeeCreateUseCase(
            _identityManager.Object,
            _employeeRepository.Object,
            _unitOfWork.Object,
            _timeProvider,
            NullLogger<EmployeeCreateUseCase>.Instance);

        var result = await useCase.ExecuteAsync(
            new EmployeeCreateRequest("Alice", "Smith", "alice@example.com", "Strong!Pass123", [IdentityConstants.Roles.Hr]));

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.IsEmpty);
        _employeeRepository.Verify(x => x.Add(It.IsAny<Employee>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateEmployee_InvalidRole_StopsBeforeCreatingUser()
    {
        _identityManager
            .Setup(x => x.ValidateRolesExistAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Error.Validation("identity.invalid_role", "Role does not exist."));

        var useCase = new EmployeeCreateUseCase(
            _identityManager.Object,
            _employeeRepository.Object,
            _unitOfWork.Object,
            _timeProvider,
            NullLogger<EmployeeCreateUseCase>.Instance);

        var result = await useCase.ExecuteAsync(
            new EmployeeCreateRequest("Alice", "Smith", "alice@example.com", "Strong!Pass123", ["NonExistent"]));

        Assert.True(result.IsFailure);
        Assert.Equal("identity.invalid_role", result.Error.Code);
        _identityManager.Verify(
            x => x.CreateUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateEmployee_WhenClaimAssignmentFails_CompensatesAndDeletesUser()
    {
        var userId = Guid.NewGuid();
        Employee? addedEmployee = null;

        _identityManager
            .Setup(x => x.ValidateRolesExistAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        _identityManager
            .Setup(x => x.CreateUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(userId);
        _employeeRepository
            .Setup(x => x.Add(It.IsAny<Employee>()))
            .Callback<Employee>(e => addedEmployee = e);
        _employeeRepository
            .Setup(x => x.FindByIdAsync(It.IsAny<EmployeeId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => addedEmployee);
        _identityManager
            .Setup(x => x.AddUserClaimsAsync(userId, It.IsAny<IReadOnlyDictionary<string, string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Error.Unexpected("claims_failed", "Failed"));
        _identityManager
            .Setup(x => x.DeleteUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var useCase = new EmployeeCreateUseCase(
            _identityManager.Object,
            _employeeRepository.Object,
            _unitOfWork.Object,
            _timeProvider,
            NullLogger<EmployeeCreateUseCase>.Instance);

        var result = await useCase.ExecuteAsync(
            new EmployeeCreateRequest("Alice", "Smith", "alice@example.com", "Strong!Pass123", [IdentityConstants.Roles.Hr]));

        Assert.True(result.IsFailure);
        _employeeRepository.Verify(x => x.Delete(It.IsAny<Employee>()), Times.Once);
        _identityManager.Verify(x => x.DeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetEmployee_WhenFound_ReturnsEmployeeDto()
    {
        var userId = Guid.NewGuid();
        var employee = Employee.Create(
            userId,
            PersonName.Create("Bob", "Jones").Value,
            DateTimeOffset.UtcNow).Value;

        _employeeRepository
            .Setup(x => x.FindByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _identityManager
            .Setup(x => x.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new IdentityUserSummary(userId, "bob@example.com", "bob@example.com"));

        var useCase = new EmployeeGetUseCase(
            _identityManager.Object,
            _employeeRepository.Object,
            NullLogger<EmployeeGetUseCase>.Instance);

        var result = await useCase.ExecuteAsync(new EmployeeGetRequest(employee.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(employee.Id, result.Value.EmployeeId);
        Assert.Equal("Bob", result.Value.FirstName);
        Assert.Equal("bob@example.com", result.Value.Email);
    }

    [Fact]
    public async Task GetEmployee_WhenNotFound_ReturnsNotFoundError()
    {
        var id = EmployeeId.New();
        _employeeRepository
            .Setup(x => x.FindByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var useCase = new EmployeeGetUseCase(
            _identityManager.Object,
            _employeeRepository.Object,
            NullLogger<EmployeeGetUseCase>.Instance);

        var result = await useCase.ExecuteAsync(new EmployeeGetRequest(id));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
