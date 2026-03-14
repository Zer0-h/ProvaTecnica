using AutoFixture;
using FluentAssertions;
using ProvaTecnica.Domain.Entities;
using ProvaTecnica.Infrastructure.Repositories.FileSystem.Client;
using System.Text.Json;

namespace ProvaTecnica.Infrastructure.Tests.Repository;

public class FsClientRepositoryTests : IDisposable
{
    private readonly string _tempFolder;
    private readonly FsClientRepository _sut;
    private readonly Fixture _fixture;

    public FsClientRepositoryTests()
    {
        _fixture = new Fixture();
        _tempFolder = Path.Combine(Path.GetTempPath(), $"fs_test_{Guid.NewGuid()}");
        _sut = new FsClientRepository(_tempFolder);
    }

    public void Dispose()
    {
        Directory.Delete(_tempFolder, recursive: true);
    }

    #region Startup

    [Fact]
    public void OnStartup_CreatesClientSubdirectory()
    {
        // Act
        var exists = Directory.Exists(Path.Combine(_tempFolder, "Client"));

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
        var client = ClientEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        var result = await _sut.AddAsync(client, TestContext.Current.CancellationToken);

        // Assert
        result.Id.Should().Be(1);
    }

    [Fact]
    public async Task AddAsync_CreatesJsonFileWithCorrectName()
    {
        // Arrange
        var client = ClientEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        // Act
        await _sut.AddAsync(client, TestContext.Current.CancellationToken);

        // Assert
        File.Exists(RecordPath(1)).Should().BeTrue();
    }

    [Fact]
    public async Task AddAsync_MultipleRecords_AssignsSequentialIds()
    {
        // Arrange
        var c1 = ClientEntity.Create(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>());
        var c2 = ClientEntity.Create(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>());
        var c3 = ClientEntity.Create(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>());

        // Act
        var first = await _sut.AddAsync(c1, TestContext.Current.CancellationToken);
        var second = await _sut.AddAsync(c2, TestContext.Current.CancellationToken);
        var third = await _sut.AddAsync(c3, TestContext.Current.CancellationToken);

        // Assert
        first.Id.Should().Be(1);
        second.Id.Should().Be(2);
        third.Id.Should().Be(3);
    }

    [Fact]
    public async Task AddAsync_UpdatesMetadataTotalAndLastIndex()
    {
        // Arrange
        var c1 = ClientEntity.Create(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>());
        var c2 = ClientEntity.Create(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>());

        // Act
        await _sut.AddAsync(c1, TestContext.Current.CancellationToken);
        await _sut.AddAsync(c2, TestContext.Current.CancellationToken);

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
        var result = await _sut.GetAllAsync(TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_AfterAdds_ReturnsAllRecords()
    {
        // Arrange
        var c1 = ClientEntity.Create(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>());
        var c2 = ClientEntity.Create(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>());

        await _sut.AddAsync(c1, TestContext.Current.CancellationToken);
        await _sut.AddAsync(c2, TestContext.Current.CancellationToken);

        // Act
        var result = (await _sut.GetAllAsync(TestContext.Current.CancellationToken)).ToList();

        // Assert
        result.Should().HaveCount(2);
    }

    #endregion GetAllAsync

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_ExistingRecord_ReturnsCorrectEntity()
    {
        // Arrange
        var client = ClientEntity.Create(
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>());

        await _sut.AddAsync(client, TestContext.Current.CancellationToken);

        // Act
        var result = await _sut.GetByIdAsync(1, TestContext.Current.CancellationToken);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Act
        var result = await _sut.GetByIdAsync(999, TestContext.Current.CancellationToken);

        // Assert
        result.Should().BeNull();
    }

    #endregion GetByIdAsync

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ExistingRecord_OverwritesFileOnDisk()
    {
        // Arrange
        var client = await _sut.AddAsync(
            ClientEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<string>()), TestContext.Current.CancellationToken);

        var newName = _fixture.Create<string>();
        var newAddress = _fixture.Create<string>();
        var newPhone = _fixture.Create<string>();

        client.Update(newName, newAddress, newPhone);

        // Act
        await _sut.UpdateAsync(client, TestContext.Current.CancellationToken);

        // Assert
        var reloaded = await _sut.GetByIdAsync(client.Id, TestContext.Current.CancellationToken);
        reloaded!.Name.Should().Be(newName);
        reloaded.Phone.Should().Be(newPhone);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingRecord_ThrowsKeyNotFoundException()
    {
        // Arrange
        var ghost = ClientEntity.Create(
            _fixture.Create<string>(),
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
            ClientEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<string>()), TestContext.Current.CancellationToken);

        // Act
        await _sut.DeleteAsync(1, TestContext.Current.CancellationToken);

        // Assert
        File.Exists(RecordPath(1)).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_ExistingRecord_DecrementsMetadataTotalRegistries()
    {
        // Arrange
        await _sut.AddAsync(
            ClientEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<string>()), TestContext.Current.CancellationToken);

        // Act
        await _sut.DeleteAsync(1, TestContext.Current.CancellationToken);

        // Assert
        ReadMetadata().TotalRegistries.Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ExistingRecord_DoesNotDecrementLastIndex()
    {
        // Arrange
        await _sut.AddAsync(
            ClientEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<string>()), TestContext.Current.CancellationToken);

        // Act
        await _sut.DeleteAsync(1, TestContext.Current.CancellationToken);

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
            ClientEntity.Create(
                _fixture.Create<string>(),
                _fixture.Create<string>(),
                _fixture.Create<string>()), TestContext.Current.CancellationToken);

        var newInstance = new FsClientRepository(_tempFolder);

        // Act
        var result = (await newInstance.GetAllAsync(TestContext.Current.CancellationToken)).ToList();

        // Assert
        result.Should().HaveCount(1);
    }

    #endregion Persistence

    private string MetadataPath => Path.Combine(_tempFolder, "Client", "_metadata.json");

    private string RecordPath(int id)
        => Path.Combine(_tempFolder, "Client", $"{id}.json");

    private FsMetadataEntity ReadMetadata()
    {
        var json = File.ReadAllText(MetadataPath);
        return JsonSerializer.Deserialize<FsMetadataEntity>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}