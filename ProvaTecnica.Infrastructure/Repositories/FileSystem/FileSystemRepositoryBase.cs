using ProvaTecnica.Domain.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProvaTecnica.Infrastructure.Repositories.FileSystem;

public abstract class FileSystemRepositoryBase<T> where T : class
{
    private readonly string _entityFolder;
    private readonly string _metadataPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    protected FileSystemRepositoryBase(string baseFolder, string entityName)
    {
        _entityFolder = Path.Combine(baseFolder, entityName);
        _metadataPath = Path.Combine(_entityFolder, "_metadata.json");

        // Ensure directory and metadata file exist on startup
        Directory.CreateDirectory(_entityFolder);
        if (!File.Exists(_metadataPath))
            WriteMetadata(new FsMetadataEntity { TotalRegistries = 0, LastIndex = 0 });
    }

    protected abstract int GetId(T entity);

    protected abstract void SetId(T entity, int id);

    public Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
    {
        var records = Directory
            .EnumerateFiles(_entityFolder, "*.json")
            .Where(f => !f.EndsWith("_metadata.json"))
            .Select(f => JsonSerializer.Deserialize<T>(File.ReadAllText(f), JsonOptions)!)
            .ToList();

        return Task.FromResult<IEnumerable<T>>(records);
    }

    public Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var path = RecordPath(id);
        if (!File.Exists(path)) return Task.FromResult<T?>(null);

        var entity = JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions);
        return Task.FromResult(entity);
    }

    public Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        var meta = ReadMetadata();
        meta.LastIndex++;
        meta.TotalRegistries++;

        SetId(entity, meta.LastIndex);
        File.WriteAllText(RecordPath(meta.LastIndex), JsonSerializer.Serialize(entity, JsonOptions));
        WriteMetadata(meta);

        return Task.FromResult(entity);
    }

    public Task<T> UpdateAsync(T entity, CancellationToken ct = default)
    {
        var id = GetId(entity);
        if (!File.Exists(RecordPath(id)))
            throw new KeyNotFoundException($"Record {id} not found in {_entityFolder}.");

        File.WriteAllText(RecordPath(id), JsonSerializer.Serialize(entity, JsonOptions));
        return Task.FromResult(entity);
    }

    public Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var path = RecordPath(id);
        if (!File.Exists(path)) return Task.CompletedTask;

        File.Delete(path);

        var meta = ReadMetadata();
        meta.TotalRegistries = Math.Max(0, meta.TotalRegistries - 1);
        WriteMetadata(meta);

        return Task.CompletedTask;
    }

    private string RecordPath(int id)
    {
        return Path.Combine(_entityFolder, $"{id}.json");
    }

    private FsMetadataEntity ReadMetadata()
    {
        var text = File.ReadAllText(_metadataPath);
        return JsonSerializer.Deserialize<FsMetadataEntity>(text, JsonOptions) ?? new FsMetadataEntity();
    }

    private void WriteMetadata(FsMetadataEntity meta)
    {
        File.WriteAllText(_metadataPath, JsonSerializer.Serialize(meta, JsonOptions));
    }
}