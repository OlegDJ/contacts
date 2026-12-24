using System.Text.Json;

namespace Contacts.Entities.MockData;

public static class JsonParser
{
    private const string PERSON_MOCK_DATA_FILE_PATH = "./MockData/person.json";

    private const string COUNTRY_MOCK_DATA_FILE_PATH = "./MockData/country.json";

    public static List<Person> GetPerson() =>
        JsonSerializer.Deserialize<List<Person>>(
            File.ReadAllText(PERSON_MOCK_DATA_FILE_PATH)
        )!;

    public static List<Country> GetCountry() =>
        JsonSerializer.Deserialize<List<Country>>(
            File.ReadAllText(COUNTRY_MOCK_DATA_FILE_PATH)
        )!;
}
