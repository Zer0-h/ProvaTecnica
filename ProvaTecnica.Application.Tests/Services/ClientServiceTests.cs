using AutoFixture;
using FluentAssertions;
using Moq;
using ProvaTecnica.Application.DTOs.Client;
using ProvaTecnica.Application.Services.Client;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Application.Tests.Services;

public class ClientServiceTests
{
    private readonly Mock<IClientRepository> _repoMock;
    private readonly ClientService _sut;
    private readonly Fixture _fixture;

    public ClientServiceTests()
    {
        _repoMock = new Mock<IClientRepository>();
        _fixture = new Fixture();
        _sut = new ClientService(_repoMock.Object);
    }

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ReturnsMappedResponses()
    {
        // Arrange
        var client1 = BuildClient(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        var client2 = BuildClient(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        _repoMock
            .Setup(r => r.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync([client1, client2]);

        // Act
        var result = (await _sut.GetAllAsync(TestContext.Current.CancellationToken)).ToList();

        // Assert
        result.Should().HaveCount(2);
        result[0].Phone.Should().Be(client1.Phone);
        result[1].Phone.Should().Be(client2.Phone);
    }

    #endregion GetAllAsync

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((ClientEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.GetByIdAsync(id))
            .Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{id}*");
    }

    #endregion GetByIdAsync

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_SetsAllFieldsCorrectly()
    {
        // Arrange
        var request = _fixture.Create<CreateClientRequest>();

        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<ClientEntity>(), TestContext.Current.CancellationToken))
            .ReturnsAsync((ClientEntity c, CancellationToken _) =>
            {
                c.Id = _fixture.Create<int>();
                return c;
            });

        // Act
        var result = await _sut.CreateAsync(request, TestContext.Current.CancellationToken);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        result.Name.Should().Be(request.Name);
        result.Phone.Should().Be(request.Phone);
        result.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    #endregion CreateAsync

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ExistingClient_UpdatesAllFields()
    {
        // Arrange
        var id = _fixture.Create<int>();

        var existing = BuildClient(
            id,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        var request = _fixture.Create<UpdateClientRequest>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync(existing);

        _repoMock
            .Setup(r => r.UpdateAsync(It.IsAny<ClientEntity>(), TestContext.Current.CancellationToken))
            .ReturnsAsync((ClientEntity c, CancellationToken _) => c);

        // Act
        var result = await _sut.UpdateAsync(id, request, TestContext.Current.CancellationToken);

        // Assert
        result.Name.Should().Be(request.Name);
        result.Address.Should().Be(request.Address);
        result.Phone.Should().Be(request.Phone);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingClient_ThrowsKeyNotFoundException()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = _fixture.Create<UpdateClientRequest>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((ClientEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.UpdateAsync(id, request))
            .Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{id}*");
    }

    #endregion UpdateAsync

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_NonExistingClient_ThrowsWithoutCallingDelete()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((ClientEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.DeleteAsync(id))
            .Should().ThrowAsync<KeyNotFoundException>();

        _repoMock.Verify(
            r => r.DeleteAsync(It.IsAny<int>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion DeleteAsync

    private static ClientEntity BuildClient(int id, string name, string address, string phone)
    {
        var c = ClientEntity.Create(name, address, phone);
        c.Id = id;
        return c;
    }
}