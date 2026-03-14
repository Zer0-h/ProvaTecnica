using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Application.DTOs.Hotel;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ProvaTecnica.IntegrationTests.Hotel;

public class HotelsIntegrationTests : IntegrationTestBase
{
    private readonly Fixture _fixture = new();

    #region GetAll

    [Fact]
    public async Task GetAll_EmptyState_Returns200WithEmptyArray()
    {
        // Act
        var response = await Client.GetAsync(
            "/api/hotels",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<List<HotelResponse>>(
            cancellationToken: TestContext.Current.CancellationToken);

        body.Should().BeEmpty();
    }

    #endregion GetAll

    #region Create

    [Fact]
    public async Task Create_ValidPayload_Returns201WithCreatedHotel()
    {
        // Arrange
        var payload = new CreateHotelRequest(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/hotels",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<HotelResponse>(
            cancellationToken: TestContext.Current.CancellationToken);

        body!.Id.Should().BeGreaterThan(0);
        body.Name.Should().Be(payload.Name);

        response.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task Create_EmptyName_Returns400()
    {
        // Arrange
        var payload = new CreateHotelRequest(
            "",
            _fixture.Create<string>());

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/hotels",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_EmptyAddress_Returns400()
    {
        // Arrange
        var payload = new CreateHotelRequest(
            _fixture.Create<string>(),
            "");

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/hotels",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion Create

    #region GetById

    [Fact]
    public async Task GetById_AfterCreate_ReturnsCorrectHotel()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();

        var created = await CreateHotelAsync(name, address);

        // Act
        var response = await Client.GetAsync(
            $"/api/hotels/{created.Id}",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<HotelResponse>(
            cancellationToken: TestContext.Current.CancellationToken);

        body!.Name.Should().Be(name);
    }

    [Fact]
    public async Task GetById_NonExistingId_Returns404()
    {
        // Act
        var response = await Client.GetAsync(
            "/api/hotels/99999",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion GetById

    #region Update

    [Fact]
    public async Task Update_ExistingHotel_Returns200WithUpdatedData()
    {
        // Arrange
        var created = await CreateHotelAsync(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        var newName = _fixture.Create<string>();
        var newAddress = _fixture.Create<string>();

        var payload = new UpdateHotelRequest(newName, newAddress);

        // Act
        var response = await Client.PutAsJsonAsync(
            $"/api/hotels/{created.Id}",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<HotelResponse>(
            cancellationToken: TestContext.Current.CancellationToken);

        body!.Name.Should().Be(newName);
    }

    [Fact]
    public async Task Update_NonExistingId_Returns404()
    {
        // Arrange
        var payload = new UpdateHotelRequest(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var response = await Client.PutAsJsonAsync(
            "/api/hotels/99999",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion Update

    #region Delete

    [Fact]
    public async Task Delete_ExistingHotel_Returns204AndIsGone()
    {
        // Arrange
        var created = await CreateHotelAsync(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var deleteResponse = await Client.DeleteAsync(
            $"/api/hotels/{created.Id}",
            TestContext.Current.CancellationToken);

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await Client.GetAsync(
            $"/api/hotels/{created.Id}",
            TestContext.Current.CancellationToken);

        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_NonExistingId_Returns404()
    {
        // Act
        var response = await Client.DeleteAsync(
            "/api/hotels/99999",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion Delete

    private async Task<HotelResponse> CreateHotelAsync(string name, string address)
    {
        var response = await Client.PostAsJsonAsync(
            "/api/hotels",
            new CreateHotelRequest(name, address),
            cancellationToken: TestContext.Current.CancellationToken);

        return (await response.Content.ReadFromJsonAsync<HotelResponse>(
            cancellationToken: TestContext.Current.CancellationToken))!;
    }
}