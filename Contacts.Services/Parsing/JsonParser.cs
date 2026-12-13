using System.Text.Json;

namespace Contacts.Services.Parsing;

public static class JsonParser
{
    /// <typeparam name="T">Type of the expected list.</typeparam>
    /// <param name="path">Project-relative path to the JSON file.</param>
    public static List<T> FileToList<T>(string path) =>
        JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path))!;
}
