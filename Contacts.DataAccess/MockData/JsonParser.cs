using System.Text.Json;
using Contacts.Entities;

namespace Contacts.DataAccess.MockData;

public static class JsonParser
{
    private static readonly string PERSON_MOCK_DATA_FILE_PATH =
        Path.Combine(AppContext.BaseDirectory, "MockData", "person.json");
    
    private static readonly string COUNTRY_MOCK_DATA_FILE_PATH =
        Path.Combine(AppContext.BaseDirectory, "MockData", "country.json");

    public static List<Person> GetPerson() =>
        JsonSerializer.Deserialize<List<Person>>(
            File.ReadAllText(PERSON_MOCK_DATA_FILE_PATH)
        )!;

    public static List<Country> GetCountry() =>
        JsonSerializer.Deserialize<List<Country>>(
            File.ReadAllText(COUNTRY_MOCK_DATA_FILE_PATH)
        )!;
}
