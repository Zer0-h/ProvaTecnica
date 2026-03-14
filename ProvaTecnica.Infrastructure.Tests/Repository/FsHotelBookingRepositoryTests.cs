using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.HotelBooking;
using System.Text.Json;

namespace ProvaTecnica.Infrastructure.Tests.Repository;

public class FsHotelBookingRepositoryTests : IDisposable
{
    private readonly string _tempFolder;
    private readonly FsHotelBookingRepository _sut;
    private readonly Fixture _fixture;

    public FsHotelBookingRepositoryTests()
    {
        _fixture = new Fixture();
        _tempFolder = Path.Combine(Path.GetTempPath(), $"fs_test_{Guid.NewGuid()}");
        _sut = new FsHotelBookingRepository(_tempFolder);
    }

    public void Dispose()
    {
        Directory.Delete(_tempFolder, recursive: true);
    }

    #region Startup

    [Fact]
    public void OnStartup_CreatesHotelBookingSubdirectory()
    {
        // Act
        var exists = Directory.Exists(Path.Combine(_tempFolder, "HotelBooking"));

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public void OnStartup_CreatesMetadataFile()
    {
        // Act
        var exists = File.Exists(MetadataPath);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public void OnStartup_MetadataInitialisedToZero()
    {
        // Act
        var meta = ReadMetadata();

        // Assert
        meta.TotalRegistries.Should().Be(0);
        meta.LastIndex.Should().Be(0);
    }

    #endregion Startup

    #region AddAsync

    [Fact]
    public async Task AddAsync_FirstRecord_AssignsIdOne()
    {
        // Arrange
        var booking = HotelBookingEntity.Create(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<int>());

        // Act
        var result = await _sut.AddAsync(booking);

        // Assert
        result.Id.Should().Be(1);
    }

    [Fact]
    public async Task AddAsync_CreatesJsonFileWithCorrectName()
    {
        // Arrange
        var booking = HotelBookingEntity.Create(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<int>());

        // Act
        await _sut.AddAsync(booking);

        // Assert
        File.Exists(RecordPath(1)).Should().BeTrue();
    }

    [Fact]
    public async Task AddAsync_PersistsAllFields()
    {
        // Arrange
        var hotelId = _fixture.Create<int>();
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();
        var clientId = _fixture.Create<int>();

        var booking = HotelBookingEntity.Create(hotelId, name, address, clientId);

        // Act
        await _sut.AddAsync(booking);
        var reloaded = await _sut.GetByIdAsync(1);

        // Assert
        reloaded!.HotelId.Should().Be(hotelId);
        reloaded.Name.Should().Be(name);
        reloaded.Address.Should().Be(address);
        reloaded.ClientId.Should().Be(clientId);
    }

    [Fact]
    public async Task AddAsync_MultipleRecords_AssignsSequentialIds()
    {
        // Arrange
        var b1 = HotelBookingEntity.Create(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<int>());
        var b2 = HotelBookingEntity.Create(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<int>());
        var b3 = HotelBookingEntity.Create(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<int>());

        // Act
        var first = await _sut.AddAsync(b1);
        var second = await _sut.AddAsync(b2);
        var third = await _sut.AddAsync(b3);

        // Assert
        first.Id.Should().Be(1);
        second.Id.Should().Be(2);
        third.Id.Should().Be(3);
    }

    [Fact]
    public async Task AddAsync_UpdatesMetadataTotalAndLastIndex()
    {
        // Arrange
        var b1 = HotelBookingEntity.Create(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<int>());
        var b2 = HotelBookingEntity.Create(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<int>());

        // Act
        await _sut.AddAsync(b1);
        await _sut.AddAsync(b2);

        // Assert
        var meta = ReadMetadata();
        meta.TotalRegistries.Should().Be(2);
        meta.LastIndex.Should().Be(2);
    }

    #endregion AddAsync

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_EmptyFolder_ReturnsEmptyCollection()
    {
        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_AfterAdds_ReturnsAllRecords()
    {
        // Arrange
        var b1 = HotelBookingEntity.Create(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<int>());
        var b2 = HotelBookingEntity.Create(_fixture.Create<int>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<int>());

        await _sut.AddAsync(b1);
        await _sut.AddAsync(b2);

        // Act
        var result = (await _sut.GetAllAsync()).ToList();

        // Assert
        result.Should().HaveCount(2);
    }

    #endregion GetAllAsync

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_ExistingRecord_ReturnsCorrectEntity()
    {
        // Arrange
        var booking = HotelBookingEntity.Create(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<int>());

        await _sut.AddAsync(booking);

        // Act
        var result = await _sut.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Act
        var result = await _sut.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    #endregion GetByIdAsync

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ExistingRecord_OverwritesAllFieldsOnDisk()
    {
        // Arrange
        var booking = await _sut.AddAsync(
            HotelBookingEntity.Create(
                _fixture.Create<int>(),
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<int>()));

        var newHotelId = _fixture.Create<int>();
        var newName = _fixture.Create<string>();
        var newAddress = _fixture.Create<string>();
        var newClientId = _fixture.Create<int>();

        booking.Update(newHotelId, newName, newAddress, newClientId);

        // Act
        await _sut.UpdateAsync(booking);

        // Assert
        var reloaded = await _sut.GetByIdAsync(booking.Id);
        reloaded!.Name.Should().Be(newName);
        reloaded.HotelId.Should().Be(newHotelId);
        reloaded.ClientId.Should().Be(newClientId);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingRecord_ThrowsKeyNotFoundException()
    {
        // Arrange
        var ghost = HotelBookingEntity.Create(
            _fixture.Create<int>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<int>());
        ghost.Id = 999;

        // Act & Assert
        await _sut.Invoking(r => r.UpdateAsync(ghost))
            .Should().ThrowAsync<KeyNotFoundException>();
    }

    #endregion UpdateAsync

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_ExistingRecord_RemovesJsonFile()
    {
        // Arrange
        await _sut.AddAsync(
            HotelBookingEntity.Create(
                _fixture.Create<int>(),
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<int>()));

        // Act
        await _sut.DeleteAsync(1);

        // Assert
        File.Exists(RecordPath(1)).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_ExistingRecord_DecrementsMetadataTotalRegistries()
    {
        // Arrange
        await _sut.AddAsync(
            HotelBookingEntity.Create(
                _fixture.Create<int>(),
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<int>()));

        // Act
        await _sut.DeleteAsync(1);

        // Assert
        ReadMetadata().TotalRegistries.Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ExistingRecord_DoesNotDecrementLastIndex()
    {
        // Arrange
        await _sut.AddAsync(
            HotelBookingEntity.Create(
                _fixture.Create<int>(),
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<int>()));

        // Act
        await _sut.DeleteAsync(1);

        // Assert
        ReadMetadata().LastIndex.Should().Be(1);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingRecord_DoesNotThrow()
    {
        // Act & Assert
        await _sut.Invoking(r => r.DeleteAsync(999))
            .Should().NotThrowAsync();
    }

    #endregion DeleteAsync

    #region Persistence

    [Fact]
    public async Task DataPersistedOnDisk_NewInstance_ReadsExistingRecords()
    {
        // Arrange
        await _sut.AddAsync(
            HotelBookingEntity.Create(
                _fixture.Create<int>(),
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<int>()));

        var newInstance = new FsHotelBookingRepository(_tempFolder);

        // Act
        var result = (await newInstance.GetAllAsync()).ToList();

        // Assert
        result.Should().HaveCount(1);
    }

    #endregion Persistence

    private string MetadataPath => Path.Combine(_tempFolder, "HotelBooking", "_metadata.json");

    private string RecordPath(int id)
        => Path.Combine(_tempFolder, "HotelBooking", $"{id}.json");

    private FsMetadataEntity ReadMetadata()
    {
        var json = File.ReadAllText(MetadataPath);
        return JsonSerializer.Deserialize<FsMetadataEntity>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}