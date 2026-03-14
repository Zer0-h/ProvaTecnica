using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Application.DTOs.Client;
using ProvaTecnica.Application.DTOs.Hotel;
using ProvaTecnica.Application.DTOs.HotelBooking;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ProvaTecnica.IntegrationTests.HotelBooking;

public class HotelBookingsIntegrationTests : IntegrationTestBase
{
    private readonly Fixture _fixture = new();

    #region Create

    [Fact]
    public async Task Create_ValidBooking_Returns201()
    {
        // Arrange
        var hotel = await CreateHotelAsync();
        var client = await CreateClientAsync();

        var payload = new CreateHotelBookingRequest(
            hotel.Id,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            client.Id);

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/hotelbookings",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<HotelBookingResponse>(
            cancellationToken: TestContext.Current.CancellationToken);

        body!.HotelId.Should().Be(hotel.Id);
        body.ClientId.Should().Be(client.Id);
    }

    [Fact]
    public async Task Create_NonExistingHotelId_Returns400()
    {
        // Arrange
        var client = await CreateClientAsync();

        var payload = new CreateHotelBookingRequest(
            99999,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            client.Id);

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/hotelbookings",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_NonExistingClientId_Returns400()
    {
        // Arrange
        var hotel = await CreateHotelAsync();

        var payload = new CreateHotelBookingRequest(
            hotel.Id,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            99999);

        // Act
        var response = await Client.PostAsJsonAsync(
            "/api/hotelbookings",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion Create

    #region GetAll

    [Fact]
    public async Task GetAll_AfterCreatingBooking_ReturnsIt()
    {
        // Arrange
        var hotel = await CreateHotelAsync();
        var client = await CreateClientAsync();

        var payload = new CreateHotelBookingRequest(
            hotel.Id,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            client.Id);

        await Client.PostAsJsonAsync(
            "/api/hotelbookings",
            payload,
            cancellationToken: TestContext.Current.CancellationToken);

        // Act
        var response = await Client.GetAsync(
            "/api/hotelbookings",
            TestContext.Current.CancellationToken);

        var body = await response.Content.ReadFromJsonAsync<List<HotelBookingResponse>>(
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        body.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAll_EmptyState_Returns200WithEmptyArray()
    {
        // Act
        var response = await Client.GetAsync(
            "/api/hotelbookings",
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<List<HotelBookingResponse>>(
            cancellationToken: TestContext.Current.CancellationToken);

        body.Should().BeEmpty();
    }

    #endregion GetAll

    private async Task<HotelResponse> CreateHotelAsync()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/hotels",
            new CreateHotelRequest(
                _fixture.Create<string>(),
                _fixture.Create<string>()),
            cancellationToken: TestContext.Current.CancellationToken);

        return (await response.Content.ReadFromJsonAsync<HotelResponse>(
            cancellationToken: TestContext.Current.CancellationToken))!;
    }

    private async Task<ClientResponse> CreateClientAsync()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/clients",
            new CreateClientRequest(
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                new string('1', 9)),
            cancellationToken: TestContext.Current.CancellationToken);

        return (await response.Content.ReadFromJsonAsync<ClientResponse>(
            cancellationToken: TestContext.Current.CancellationToken))!;
    }
}