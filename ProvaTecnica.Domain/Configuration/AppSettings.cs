namespace ProvaTecnica.Domain.Configuration;

public enum DataType
{ FS, DB }

public class AppSettings
{
    public DataType DataType { get; set; } = DataType.FS;

    public string FsFolder { get; set; } = "data";
}