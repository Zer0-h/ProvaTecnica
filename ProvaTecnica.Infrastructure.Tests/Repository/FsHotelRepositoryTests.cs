using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.Hotel;
using System.Text.Json;

namespace ProvaTecnica.Infrastructure.Tests.Repository;

public class FsHotelRepositoryTests : IDisposable
{
    private readonly string _tempFolder;
    private readonly FsHotelRepository _sut;
    private readonly Fixture _fixture;

    public FsHotelRepositoryTests()
    {
        _fixture = new Fixture();
        _tempFolder = Path.Combine(Path.GetTempPath(), $"fs_test_{Guid.NewGuid()}");
        _sut = new FsHotelRepository(_tempFolder);
    }

    public void Dispose()
    {
        Directory.Delete(_tempFolder, recursive: true);
    }

    #region Startup

    [Fact]
    public void OnStartup_CreatesEntitySubdirectory()
    {
        // Act
        var exists = Directory.Exists(Path.Combine(_tempFolder, "Hotel"));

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
        var hotel = HotelEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var result = await _sut.AddAsync(hotel);

        // Assert
        result.Id.Should().Be(1);
    }

    [Fact]
    public async Task AddAsync_CreatesJsonFileWithCorrectName()
    {
        // Arrange
        var hotel = HotelEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        await _sut.AddAsync(hotel);

        // Assert
        File.Exists(RecordPath(1)).Should().BeTrue();
    }

    [Fact]
    public async Task AddAsync_MultipleRecords_AssignsSequentialIds()
    {
        // Arrange
        var h1 = HotelEntity.Create(_fixture.Create<string>(), _fixture.Create<string>());
        var h2 = HotelEntity.Create(_fixture.Create<string>(), _fixture.Create<string>());
        var h3 = HotelEntity.Create(_fixture.Create<string>(), _fixture.Create<string>());

        // Act
        var first = await _sut.AddAsync(h1);
        var second = await _sut.AddAsync(h2);
        var third = await _sut.AddAsync(h3);

        // Assert
        first.Id.Should().Be(1);
        second.Id.Should().Be(2);
        third.Id.Should().Be(3);
    }

    [Fact]
    public async Task AddAsync_UpdatesMetadataTotalAndLastIndex()
    {
        // Arrange
        var h1 = HotelEntity.Create(_fixture.Create<string>(), _fixture.Create<string>());
        var h2 = HotelEntity.Create(_fixture.Create<string>(), _fixture.Create<string>());

        // Act
        await _sut.AddAsync(h1);
        await _sut.AddAsync(h2);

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
        var h1 = HotelEntity.Create(_fixture.Create<string>(), _fixture.Create<string>());
        var h2 = HotelEntity.Create(_fixture.Create<string>(), _fixture.Create<string>());

        await _sut.AddAsync(h1);
        await _sut.AddAsync(h2);

        // Act
        var result = (await _sut.GetAllAsync()).ToList();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_DoesNotReturnMetadataFile()
    {
        // Arrange
        var hotel = HotelEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        await _sut.AddAsync(hotel);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().AllSatisfy(h => h.Name.Should().NotBeNullOrWhiteSpace());
    }

    #endregion GetAllAsync

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_ExistingRecord_ReturnsCorrectEntity()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();

        await _sut.AddAsync(HotelEntity.Create(name, address));

        // Act
        var result = await _sut.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be(name);
        result.Address.Should().Be(address);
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
    public async Task UpdateAsync_ExistingRecord_OverwritesFileOnDisk()
    {
        // Arrange
        var hotel = await _sut.AddAsync(
            HotelEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>()));

        var newName = _fixture.Create<string>();
        var newAddress = _fixture.Create<string>();

        hotel.Update(newName, newAddress);

        // Act
        await _sut.UpdateAsync(hotel);

        // Assert
        var reloaded = await _sut.GetByIdAsync(hotel.Id);
        reloaded!.Name.Should().Be(newName);
        reloaded.Address.Should().Be(newAddress);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingRecord_ThrowsKeyNotFoundException()
    {
        // Arrange
        var ghost = HotelEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>());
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
            HotelEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>()));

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
            HotelEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>()));

        // Act
        await _sut.DeleteAsync(1);

        // Assert
        var meta = ReadMetadata();
        meta.TotalRegistries.Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ExistingRecord_DoesNotDecrementLastIndex()
    {
        // Arrange
        await _sut.AddAsync(
            HotelEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>()));

        // Act
        await _sut.DeleteAsync(1);

        // Assert
        var meta = ReadMetadata();
        meta.LastIndex.Should().Be(1);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingRecord_DoesNotThrow()
    {
        // Act & Assert
        await _sut.Invoking(r => r.DeleteAsync(999))
            .Should().NotThrowAsync();
    }

    #endregion DeleteAsync

    #region IdSequence

    [Fact]
    public async Task DeleteThenAdd_AssignsNextSequentialId()
    {
        // Arrange
        await _sut.AddAsync(
            HotelEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>()));

        await _sut.DeleteAsync(1);

        var nextHotel = HotelEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var next = await _sut.AddAsync(nextHotel);

        // Assert
        next.Id.Should().Be(2);
    }

    #endregion IdSequence

    #region Persistence

    [Fact]
    public async Task DataPersistedOnDisk_NewInstance_ReadsExistingRecords()
    {
        // Arrange
        var name = _fixture.Create<string>();
        var address = _fixture.Create<string>();

        await _sut.AddAsync(HotelEntity.Create(name, address));

        var newInstance = new FsHotelRepository(_tempFolder);

        // Act
        var result = (await newInstance.GetAllAsync()).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].Name.Should().Be(name);
    }

    #endregion Persistence

    private string MetadataPath => Path.Combine(_tempFolder, "Hotel", "_metadata.json");

    private string RecordPath(int id)
        => Path.Combine(_tempFolder, "Hotel", $"{id}.json");

    private FsMetadataEntity ReadMetadata()
    {
        var json = File.ReadAllText(MetadataPath);
        return JsonSerializer.Deserialize<FsMetadataEntity>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}