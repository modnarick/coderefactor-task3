using System.Text.Json;

namespace AutoServiceApp.Storage;

public class JsonFileStore<T> : IDataProvider<T>
{
    public string Folder { get; private set; }
    public JsonSerializerOptions Options { get; private set; } = new() { WriteIndented = true };
    private const string FileIsBroken = ".broken.";

    public JsonFileStore()
    {
        var root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        Folder = Path.Combine(root, "AutoServiceApp");
        Directory.CreateDirectory(Folder);
    }

    public JsonFileStore(string folder)
    {
        Folder = folder;
        Directory.CreateDirectory(Folder);
    }

    public List<T> Load(string name)
    {
        var file = Path.Combine(Folder, name);
        if (!File.Exists(file))
            return new List<T>();

        try
        {
            var json = File.ReadAllText(file);
            return JsonSerializer.Deserialize<List<T>>(json, Options) ?? new List<T>();
        }
        catch
        {
            var bad = Path.Combine(Folder, name + FileIsBroken + DateTime.Now.Ticks);
            try { File.Copy(file, bad); } catch { }
            return new List<T>();
        }
    }

    public void Save(string name, List<T> values)
    {
        var file = Path.Combine(Folder, name);
        var json = JsonSerializer.Serialize(values, Options);
        File.WriteAllText(file, json);
    }
}
