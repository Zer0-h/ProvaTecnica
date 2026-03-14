using AutoFixture;
using FluentAssertions;
using Moq;
using ProvaTecnica.Application.DTOs.Hotel;
using ProvaTecnica.Application.Services.Hotel;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Domain.Interfaces;

namespace ProvaTecnica.Application.Tests.Services;

public class HotelServiceTests
{
    private readonly Mock<IHotelRepository> _repoMock;
    private readonly HotelService _sut;
    private readonly Fixture _fixture;

    public HotelServiceTests()
    {
        _repoMock = new Mock<IHotelRepository>();
        _fixture = new Fixture();
        _sut = new HotelService(_repoMock.Object);
    }

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ReturnsMappedResponses()
    {
        // Arrange
        var hotel1 = BuildHotel(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        var hotel2 = BuildHotel(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        _repoMock
            .Setup(r => r.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync([hotel1, hotel2]);

        // Act
        var result = (await _sut.GetAllAsync(TestContext.Current.CancellationToken)).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(r => r.Id.Should().BeGreaterThan(0));
    }

    [Fact]
    public async Task GetAllAsync_EmptyRepository_ReturnsEmptyList()
    {
        // Arrange
        _repoMock
            .Setup(r => r.GetAllAsync(TestContext.Current.CancellationToken))
            .ReturnsAsync([]);

        // Act
        var result = await _sut.GetAllAsync(TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeEmpty();
    }

    #endregion GetAllAsync

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsMappedHotel()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var hotel = BuildHotel(id, _fixture.Create<string>(), _fixture.Create<string>());

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync(hotel);

        // Act
        var result = await _sut.GetByIdAsync(id, TestContext.Current.CancellationToken);

        // Assert
        result.Id.Should().Be(id);
        result.Name.Should().Be(hotel.Name);
        result.Address.Should().Be(hotel.Address);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.GetByIdAsync(id))
            .Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{id}*");
    }

    #endregion GetByIdAsync

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_ValidRequest_CallsRepositoryAndReturnsResponse()
    {
        // Arrange
        var request = _fixture.Create<CreateHotelRequest>();

        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<HotelEntity>(), TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelEntity h, CancellationToken _) =>
            {
                h.Id = _fixture.Create<int>();
                return h;
            });

        // Act
        var result = await _sut.CreateAsync(request, TestContext.Current.CancellationToken);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        result.Name.Should().Be(request.Name);
        result.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        _repoMock.Verify(
            r => r.AddAsync(It.IsAny<HotelEntity>(), TestContext.Current.CancellationToken),
            Times.Once);
    }

    #endregion CreateAsync

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ExistingHotel_UpdatesNameAndAddress()
    {
        // Arrange
        var id = _fixture.Create<int>();

        var existing = BuildHotel(
            id,
            _fixture.Create<string>(),
            _fixture.Create<string>());

        var request = _fixture.Create<UpdateHotelRequest>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync(existing);

        _repoMock
            .Setup(r => r.UpdateAsync(It.IsAny<HotelEntity>(), TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelEntity h, CancellationToken _) => h);

        // Act
        var result = await _sut.UpdateAsync(id, request, TestContext.Current.CancellationToken);

        // Assert
        result.Name.Should().Be(request.Name);
        result.Address.Should().Be(request.Address);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingHotel_ThrowsKeyNotFoundException()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var request = _fixture.Create<UpdateHotelRequest>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.UpdateAsync(id, request))
            .Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{id}*");
    }

    #endregion UpdateAsync

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_ExistingHotel_DelegatesToRepository()
    {
        // Arrange
        var id = _fixture.Create<int>();
        var hotel = BuildHotel(id, _fixture.Create<string>(), _fixture.Create<string>());

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync(hotel);

        _repoMock
            .Setup(r => r.DeleteAsync(id, TestContext.Current.CancellationToken))
            .Returns(Task.CompletedTask);

        // Act
        await _sut.DeleteAsync(id, TestContext.Current.CancellationToken);

        // Assert
        _repoMock.Verify(r => r.DeleteAsync(id, TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingHotel_ThrowsKeyNotFoundWithoutCallingDelete()
    {
        // Arrange
        var id = _fixture.Create<int>();

        _repoMock
            .Setup(r => r.GetByIdAsync(id, TestContext.Current.CancellationToken))
            .ReturnsAsync((HotelEntity?)null);

        // Act & Assert
        await _sut.Invoking(s => s.DeleteAsync(id))
            .Should().ThrowAsync<KeyNotFoundException>();

        _repoMock.Verify(
            r => r.DeleteAsync(It.IsAny<int>(), TestContext.Current.CancellationToken),
            Times.Never);
    }

    #endregion DeleteAsync

    private static HotelEntity BuildHotel(int id, string name, string address)
    {
        var h = HotelEntity.Create(name, address);
        h.Id = id;
        return h;
    }
}