using AutoFixture;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProvaTecnica.Api.Controllers;
using ProvaTecnica.Application.DTOs.Hotel;
using ProvaTecnica.Application.Interfaces.Hotel;

namespace ProvaTecnica.Api.Tests.Controllers;

public class HotelsControllerTests
{
    private readonly Mock<IHotelService> _serviceMock;
    private readonly HotelsController _sut;
    private readonly Fixture _fixture;

    public HotelsControllerTests()
    {
        _serviceMock = new Mock<IHotelService>();
        _fixture = new Fixture();
        _sut = new HotelsController(_serviceMock.Object);
    }

    #region GetAll

    [Fact]
    public async Task GetAll_ServiceReturnsHotels_Returns200WithList()
    {
        // Arrange
        var hotels = _fixture.CreateMany<HotelResponse>(2).ToList();

        _serviceMock
            .Setup(s => s.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync(hotels);

        // Act
        var result = await _sut.GetAll(TestContext.Current.CancellationToken);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(200);
        ok.Value.Should().BeEquivalentTo(hotels);
    }

    [Fact]
    public async Task GetAll_ServiceReturnsEmpty_Returns200WithEmptyList()
    {
        // Arrange
        _serviceMock
            .Setup(s => s.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync([]);

        // Act
        var result = await _sut.GetAll(TestContext.Current.CancellationToken);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        (ok.Value as IEnumerable<HotelResponse>).Should().BeEmpty();
    }

    #endregion GetAll

    #region GetById

    [Fact]
    public async Task GetById_ExistingId_Returns200WithHotel()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var hotel = _fixture.Create<HotelResponse>();

        _serviceMock
            .Setup(s => s.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync(hotel);

        // Act
        var result = await _sut.GetById(id, TestContext.Current.CancellationToken);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(hotel);
    }

    [Fact]
    public async Task GetById_ServiceThrowsKeyNotFound_BubblesUp()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _serviceMock
            .Setup(s => s.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ThrowsAsync(new KeyNotFoundException());

        // Act & Assert
        await _sut.Invoking(c => c.GetById(id, TestContext.Current.CancellationToken))
            .Should().ThrowAsync<KeyNotFoundException>();
    }

    #endregion GetById

    #region Create

    [Fact]
    public async Task Create_ValidRequest_Returns201WithLocationHeader()
    {
        // Arrange
        var request = _fixture.Create<CreateHotelRequest>();
        var created = _fixture.Create<HotelResponse>();

        _serviceMock
            .Setup(s => s.CreateAsync(request, TestContext.Current.CancellationToken))
            .ReturnsAsync(created);

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        var createdAt = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdAt.StatusCode.Should().Be(201);
        createdAt.Value.Should().BeEquivalentTo(created);
        createdAt.RouteValues!["id"].Should().Be(created.Id);
    }

    [Fact]
    public async Task Create_EmptyName_Returns400WithErrors()
    {
        // Arrange
        var request = new CreateHotelRequest(
            "",
            _fixture.Create<string>());

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        bad.StatusCode.Should().Be(400);

        _serviceMock.Verify(
            s => s.CreateAsync(It.IsAny<CreateHotelRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    [Fact]
    public async Task Create_EmptyAddress_Returns400()
    {
        // Arrange
        var request = new CreateHotelRequest(
            _fixture.Create<string>(),
            "");

        // Act
        var result = await _sut.Create(request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.CreateAsync(It.IsAny<CreateHotelRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion Create

    #region Update

    [Fact]
    public async Task Update_ValidRequest_Returns200WithUpdatedHotel()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = _fixture.Create<UpdateHotelRequest>();
        var updated = _fixture.Create<HotelResponse>();

        _serviceMock
            .Setup(s => s.UpdateAsync(id, request, TestContext.Current.CancellationToken))
            .ReturnsAsync(updated);

        // Act
        var result = await _sut.Update(id, request, TestContext.Current.CancellationToken);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(updated);
    }

    [Fact]
    public async Task Update_InvalidRequest_Returns400WithoutCallingService()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = new UpdateHotelRequest(
            "",
            _fixture.Create<string>());

        // Act
        var result = await _sut.Update(id, request, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _serviceMock.Verify(
            s => s.UpdateAsync(It.IsAny<int>(), It.IsAny<UpdateHotelRequest>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    [Fact]
    public async Task Update_ServiceThrowsKeyNotFound_BubblesUp()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = _fixture.Create<UpdateHotelRequest>();

        _serviceMock
            .Setup(s => s.UpdateAsync(id, It.IsAny<UpdateHotelRequest>(), TestContext.Current.CancellationToken))
            .ThrowsAsync(new KeyNotFoundException());

        // Act & Assert
        await _sut.Invoking(c => c.Update(id, request, TestContext.Current.CancellationToken))
            .Should().ThrowAsync<KeyNotFoundException>();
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
        result.Should().BeOfType<NoContentResult>()
            .Which.StatusCode.Should().Be(204);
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