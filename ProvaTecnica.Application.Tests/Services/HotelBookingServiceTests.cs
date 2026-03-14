using AutoFixture;
using FluentAssertions;
using Moq;
using ProvaTecnica.Application.DTOs.HotelBooking;
using ProvaTecnica.Application.Services.HotelBooking;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Application.Tests.Services;

public class HotelBookingServiceTests
{
    private readonly Mock<IHotelBookingRepository> _bookingRepoMock;
    private readonly Mock<IHotelRepository> _hotelRepoMock;
    private readonly Mock<IClientRepository> _clientRepoMock;
    private readonly HotelBookingService _sut;
    private readonly Fixture _fixture;

    public HotelBookingServiceTests()
    {
        _bookingRepoMock = new Mock<IHotelBookingRepository>();
        _hotelRepoMock = new Mock<IHotelRepository>();
        _clientRepoMock = new Mock<IClientRepository>();
        _fixture = new Fixture();

        _sut = new HotelBookingService(
            _bookingRepoMock.Object,
            _hotelRepoMock.Object,
            _clientRepoMock.Object);
    }

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ReturnsMappedBookings()
    {
        // Arrange
        var booking = BuildBooking(
            _fixture.Create<int>(),
            _fixture.Create<int>(),
            _fixture.Create<int>());

        _bookingRepoMock
            .Setup(r => r.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync([booking]);

        // Act
        var result = (await _sut.GetAllAsync(TestContext.Current.CancellationToken)).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].HotelId.Should().Be(booking.HotelId);
        result[0].ClientId.Should().Be(booking.ClientId);
    }

    #endregion GetAllAsync

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_ValidFKs_CreatesAndReturnsBooking()
    {
        // Arrange
        var hotelId = _fixture.Create<int>();
        var clientId = _fixture.Create<int>();

        var request = new CreateHotelBookingRequest(
            hotelId,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            clientId);

        _hotelRepoMock
            .Setup(r => r.GetByIdAsync(hotelId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildHotel(hotelId));

        _clientRepoMock
            .Setup(r => r.GetByIdAsync(clientId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildClient(clientId));

        _bookingRepoMock
            .Setup(r => r.AddAsync(It.IsAny<HotelBookingEntity>(), TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelBookingEntity b, CancellationToken _) =>
            {
                b.Id = _fixture.Create<int>();
                return b;
            });

        // Act
        var result = await _sut.CreateAsync(request, TestContext.Current.CancellationToken);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        result.HotelId.Should().Be(hotelId);
        result.ClientId.Should().Be(clientId);
    }

    [Fact]
    public async Task CreateAsync_NonExistingHotel_ThrowsArgumentException()
    {
        // Arrange
        var hotelId = _fixture.Create<int>();
        var request = new CreateHotelBookingRequest(
            hotelId,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<int>());

        _hotelRepoMock
            .Setup(r => r.GetByIdAsync(hotelId, TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.CreateAsync(request))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage($"*Hotel {hotelId}*");

        _bookingRepoMock.Verify(
            r => r.AddAsync(It.IsAny<HotelBookingEntity>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NonExistingClient_ThrowsArgumentException()
    {
        // Arrange
        var hotelId = _fixture.Create<int>();
        var clientId = _fixture.Create<int>();

        var request = new CreateHotelBookingRequest(
            hotelId,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            clientId);

        _hotelRepoMock
            .Setup(r => r.GetByIdAsync(hotelId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildHotel(hotelId));

        _clientRepoMock
            .Setup(r => r.GetByIdAsync(clientId, TestContext.Current.CancellationToken))
            .ReturnsAsync((ClientEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.CreateAsync(request))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage($"*Client {clientId}*");

        _bookingRepoMock.Verify(
            r => r.AddAsync(It.IsAny<HotelBookingEntity>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion CreateAsync

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAllFields()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var existing = BuildBooking(id, _fixture.Create<int>(), _fixture.Create<int>());

        var newHotelId = _fixture.Create<int>();
        var newClientId = _fixture.Create<int>();

        var request = new UpdateHotelBookingRequest(
            newHotelId,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            newClientId);

        _bookingRepoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync(existing);

        _hotelRepoMock
            .Setup(r => r.GetByIdAsync(newHotelId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildHotel(newHotelId));

        _clientRepoMock
            .Setup(r => r.GetByIdAsync(newClientId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildClient(newClientId));

        _bookingRepoMock
            .Setup(r => r.UpdateAsync(It.IsAny<HotelBookingEntity>(), TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelBookingEntity b, CancellationToken _) => b);

        // Act
        var result = await _sut.UpdateAsync(id, request, TestContext.Current.CancellationToken);

        // Assert
        result.HotelId.Should().Be(newHotelId);
        result.ClientId.Should().Be(newClientId);
        result.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingBooking_ThrowsKeyNotFoundException()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = _fixture.Create<UpdateHotelBookingRequest>();

        _bookingRepoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelBookingEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.UpdateAsync(id, request))
            .Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{id}*");
    }

    #endregion UpdateAsync

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_ExistingBooking_DelegatesToRepository()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var booking = BuildBooking(id, _fixture.Create<int>(), _fixture.Create<int>());

        _bookingRepoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync(booking);

        _bookingRepoMock
            .Setup(r => r.DeleteAsync(id, TestContext.Current.CancellationToken))
            .Returns(Task.CompletedTask);

        // Act
        await _sut.DeleteAsync(id, TestContext.Current.CancellationToken);

        // Assert
        _bookingRepoMock.Verify(r => r.DeleteAsync(id, TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingBooking_ThrowsWithoutCallingDelete()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _bookingRepoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelBookingEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.DeleteAsync(id))
            .Should().ThrowAsync<KeyNotFoundException>();

        _bookingRepoMock.Verify(
            r => r.DeleteAsync(It.IsAny<int>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion DeleteAsync

    private static HotelBookingEntity BuildBooking(int id, int hotelId, int clientId)
    {
        var b = HotelBookingEntity.Create(hotelId, "Suite", "Address", clientId);
        b.Id = id;
        return b;
    }

    private static HotelEntity BuildHotel(int id)
    {
        var h = HotelEntity.Create("H", "A");
        h.Id = id;
        return h;
    }

    private static ClientEntity BuildClient(int id)
    {
        var c = ClientEntity.Create("C", "A", "600");
        c.Id = id;
        return c;
    }
}