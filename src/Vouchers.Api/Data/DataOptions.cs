namespace Vouchers.Api.Data;

public sealed class DataOptions
{
    public const string Section = "Data";

    /// <summary>
    /// Folder holding the database, the encryption key ring and backups.
    /// A relative path is resolved against the application content root.
    /// Not named "data": that would collide with the Data source folder on Windows.
    /// </summary>
    public string Path { get; set; } = "App_Data";

    public string DatabaseFile => System.IO.Path.Combine(Path, "vouchers.db");
    public string KeysFolder => System.IO.Path.Combine(Path, "keys");
    public string BackupsFolder => System.IO.Path.Combine(Path, "backups");
}
