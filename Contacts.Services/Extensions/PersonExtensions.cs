using Contacts.Entities;
using Contacts.Dtos.People;
using Contacts.Dtos.Enums;

namespace Contacts.Services.Extensions;

public static class PersonExtensions
{
    public static PersonResponse ToPersonResponse(this Person person) =>
        new()
        {
            Id = person.Id,
            Name = person.Name,
            Surname = person.Surname,
            Gender = ParseGender(person.Gender),
            BirthDate = person.BirthDate,
            EmailAddress = person.EmailAddress,
            PhoneNumber = person.PhoneNumber,
            HomeAddress = person.HomeAddress,
            CountryId = person.CountryId,
            Note = person.Note
        };

    private static Gender? ParseGender(string? gender)
    {
        if (gender == null) return null;

        if (!Enum.TryParse(gender, out Gender result) || !Enum.IsDefined(result))
            throw new InvalidOperationException($"Invalid gender \"{gender}\".");
        else return result;
    }

    public static Person ToPerson(this PersonAddRequest request) =>
        MapRequestToPerson(request);

    // TODO: Use this extension.
    public static Person ToPerson(this PersonEditRequest request)
    {
        Person person = MapRequestToPerson(request);

        person.Id = request.Id;

        return person;
    }

    private static Person MapRequestToPerson(PersonRequest request)
    {
        return new()
        {
            Name = request.Name,
            Surname = request.Surname,
            Gender = request.Gender?.ToString(),
            BirthDate = request.BirthDate,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            HomeAddress = request.HomeAddress,
            CountryId = request.CountryId,
            Note = request.Note
        };
    }
}
