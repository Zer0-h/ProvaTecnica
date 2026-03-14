using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Application.DTOs.Client;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ProvaTecnica.IntegrationTests.Client;

public class ClientsIntegrationTests : IntegrationTestBase
{
    private readonly Fixture _fixture = new();

    #region GetAll

    [Fact]
    public async Task GetAll_EmptyState_Returns200WithEmptyArray()
    {
        // Act
        var response = await Client.GetAsync(
            "/api/clients",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<List<ClientResponse>>(
            cancellationToken: TestContext.Current.CancellationToken);

        body.Should().BeEmpty();
    }

    #endregion GetAll

    #region Create

    [Fact]
    public async Task Create_ValidPayload_Returns201WithCreatedClient()
    {
        // Arrange
        var payload = new CreateClientRequest(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            new string('1', 9));

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/clients",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<ClientResponse>(
            cancellationToken: TestContext.Current.CancellationToken);

        body!.Id.Should().BeGreaterThan(0);
        body.Name.Should().Be(payload.Name);
        body.Phone.Should().Be(payload.Phone);

        response.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task Create_EmptyName_Returns400()
    {
        // Arrange
        var payload = new CreateClientRequest(
            "",
            _fixture.Create<string>(),
            new string('1', 9));

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/clients",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_EmptyPhone_Returns400()
    {
        // Arrange
        var payload = new CreateClientRequest(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            "");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/clients",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion Create

    #region GetById

    [Fact]
    public async Task GetById_AfterCreate_ReturnsCorrectClient()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();
        var phone = new string('1', 9);

        var created = await CreateClientAsync(name, address, phone);

        // Act
        var response = await Client.GetAsync(
            $"/api/clients/{created.Id}",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<ClientResponse>(
            cancellationToken: TestContext.Current.CancellationToken);

        body!.Name.Should().Be(name);
        body.Phone.Should().Be(phone);
    }

    [Fact]
    public async Task GetById_NonExistingId_Returns404()
    {
        // Act
        var response = await Client.GetAsync(
            "/api/clients/99999",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion GetById

    #region Update

    [Fact]
    public async Task Update_ExistingClient_Returns200WithUpdatedData()
    {
        // Arrange
        var created = await CreateClientAsync(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            new string('1', 9));

        var newName = _fixture.Create<string>();
        var newAddress = _fixture.Create<string>();
        var newPhone = new string('2', 9);

        var payload = new UpdateClientRequest(newName, newAddress, newPhone);

        // Act
        var response = await Client.PutAsJsonAsync(
            $"/api/clients/{created.Id}",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<ClientResponse>(
            cancellationToken: TestContext.Current.CancellationToken);

        body!.Name.Should().Be(newName);
        body.Phone.Should().Be(newPhone);
    }

    [Fact]
    public async Task Update_NonExistingId_Returns404()
    {
        // Arrange
        var payload = new UpdateClientRequest(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            new string('1', 9));

        // Act
        var response = await Client.PutAsJsonAsync(
            "/api/clients/99999",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_InvalidPayload_Returns400()
    {
        // Arrange
        var created = await CreateClientAsync(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            new string('1', 9));

        var payload = new UpdateClientRequest(
            "",
            _fixture.Create<string>(),
            new string('1', 9));

        // Act
        var response = await Client.PutAsJsonAsync(
            $"/api/clients/{created.Id}",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion Update

    #region Delete

    [Fact]
    public async Task Delete_ExistingClient_Returns204AndIsGone()
    {
        // Arrange
        var created = await CreateClientAsync(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            new string('1', 9));

        // Act
        var deleteResponse = await Client.DeleteAsync(
            $"/api/clients/{created.Id}",
            TestContext.Current.CancellationToken);

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await Client.GetAsync(
            $"/api/clients/{created.Id}",
            TestContext.Current.CancellationToken);

        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingId_Returns404()
    {
        // Act
        var response = await Client.DeleteAsync(
            "/api/clients/99999",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion Delete

    private async Task<ClientResponse> CreateClientAsync(string name, string address, string phone)
    {
        var response = await Client.PostAsJsonAsync(
            "/api/clients",
            new CreateClientRequest(name, address, phone),
            cancellationToken: TestContext.Current.CancellationToken);

        return (await response.Content.ReadFromJsonAsync<ClientResponse>(
            cancellationToken: TestContext.Current.CancellationToken))!;
    }
}