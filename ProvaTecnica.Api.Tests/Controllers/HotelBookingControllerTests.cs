using AutoFixture;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProvaTecnica.Api.Controllers;
using ProvaTecnica.Application.DTOs.HotelBooking;
using ProvaTecnica.Application.Interfaces.HotelBooking;

namespace ProvaTecnica.Api.Tests.Controllers;

public class HotelBookingControllerTests
{
    private readonly Mock<IHotelBookingService> _serviceMock;
    private readonly HotelBookingsController _sut;
    private readonly Fixture _fixture;

    public HotelBookingControllerTests()
    {
        _serviceMock = new Mock<IHotelBookingService>();
        _fixture = new Fixture();
        _sut = new HotelBookingsController(_serviceMock.Object);
    }

    #region GetAll

    [Fact]
    public async Task GetAll_Returns200WithBookings()
    {
        // Arrange
        var bookings = _fixture.CreateMany<HotelBookingResponse>(1).ToList();

        _serviceMock
            .Setup(s => s.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync(bookings);

        // Act
        var result = await _sut.GetAll(TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(bookings);
    }

    #endregion GetAll

    #region Create

    [Fact]
    public async Task Create_ValidRequest_Returns201()
    {
        // Arrange
        var request = _fixture.Create<CreateHotelBookingRequest>();
        var created = _fixture.Create<HotelBookingResponse>();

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
    public async Task Create_ZeroHotelId_Returns400WithoutCallingService()
    {
        // Arrange
        var request = new CreateHotelBookingRequest(
            0,
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<int>());

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.CreateAsync(It.IsAny<CreateHotelBookingRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    [Fact]
    public async Task Create_ZeroClientId_Returns400WithoutCallingService()
    {
        // Arrange
        var request = new CreateHotelBookingRequest(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            0);

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.CreateAsync(It.IsAny<CreateHotelBookingRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    [Fact]
    public async Task Create_EmptyName_Returns400WithoutCallingService()
    {
        // Arrange
        var request = new CreateHotelBookingRequest(
            _fixture.Create<int>(),
            "",
            _fixture.Create<string>(),
            _fixture.Create<int>());

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.CreateAsync(It.IsAny<CreateHotelBookingRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion Create

    #region Update

    [Fact]
    public async Task Update_ValidRequest_Returns200()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = _fixture.Create<UpdateHotelBookingRequest>();
        var updated = _fixture.Create<HotelBookingResponse>();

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
        var request = new UpdateHotelBookingRequest(
            0,
            "",
            _fixture.Create<string>(),
            0);

        // Act
        var result = await _sut.Update(id, request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.UpdateAsync(It.IsAny<int>(), It.IsAny<UpdateHotelBookingRequest>(), TestContext.Current.CancellationToken),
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