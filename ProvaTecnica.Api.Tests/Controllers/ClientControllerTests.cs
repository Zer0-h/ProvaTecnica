using AutoFixture;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProvaTecnica.Api.Controllers;
using ProvaTecnica.Application.DTOs.Client;
using ProvaTecnica.Application.Interfaces.Client;

namespace ProvaTecnica.Api.Tests.Controllers;

public class ClientControllerTests
{
    private readonly Mock<IClientService> _serviceMock;
    private readonly ClientsController _sut;
    private readonly Fixture _fixture;

    public ClientControllerTests()
    {
        _serviceMock = new Mock<IClientService>();
        _fixture = new Fixture();
        _sut = new ClientsController(_serviceMock.Object);
    }

    #region GetAll

    [Fact]
    public async Task GetAll_Returns200WithAllClients()
    {
        // Arrange
        var clients = _fixture.CreateMany<ClientResponse>(1).ToList();
        _serviceMock
            .Setup(s => s.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync(clients);

        // Act
        var result = await _sut.GetAll(TestContext.Current.CancellationToken);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(clients);
    }

    #endregion GetAll

    #region Create

    [Fact]
    public async Task Create_ValidRequest_Returns201()
    {
        // Arrange
        var request = _fixture.Create<CreateClientRequest>();
        var created = _fixture.Create<ClientResponse>();

        _serviceMock
            .Setup(s => s.CreateAsync(request, TestContext.Current.CancellationToken))
            .ReturnsAsync(created);

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        var createdAt = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdAt.StatusCode.Should().Be(201);
        createdAt.RouteValues!["id"].Should().Be(created.Id);
    }

    [Fact]
    public async Task Create_EmptyName_Returns400WithoutCallingService()
    {
        // Arrange
        var request = new CreateClientRequest(
            "",
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.CreateAsync(It.IsAny<CreateClientRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    [Fact]
    public async Task Create_EmptyPhone_Returns400WithoutCallingService()
    {
        // Arrange
        var request = new CreateClientRequest(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            "");

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.CreateAsync(It.IsAny<CreateClientRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion Create

    #region Update

    [Fact]
    public async Task Update_ValidRequest_Returns200()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = _fixture.Create<UpdateClientRequest>();
        var updated = _fixture.Create<ClientResponse>();

        _serviceMock
            .Setup(s => s.UpdateAsync(id, request, TestContext.Current.CancellationToken))
            .ReturnsAsync(updated);

        // Act
        var result = await _sut.Update(id, request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(updated);
    }

    [Fact]
    public async Task Update_InvalidRequest_Returns400WithoutCallingService()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = new UpdateClientRequest(
            "",
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var result = await _sut.Update(id, request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.UpdateAsync(It.IsAny<int>(), It.IsAny<UpdateClientRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion Update

    #region Delete

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _serviceMock
            .Setup(s => s.DeleteAsync(id, TestContext.Current.CancellationToken))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.Delete(id, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_ServiceThrowsKeyNotFound_BubblesUp()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _serviceMock
            .Setup(s => s.DeleteAsync(id, TestContext.Current.CancellationToken))
            .ThrowsAsync(new KeyNotFoundException());

        // Act & Assert
        await _sut.Invoking(c => c.Delete(id, TestContext.Current.CancellationToken))
            .Should().ThrowAsync<KeyNotFoundException>();
    }

    #endregion Delete
}