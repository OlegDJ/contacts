using Contacts.Entities;

namespace Contacts.Dtos.People;

public static class PersonExtensions
{
    public static PersonResponse ToPersonResponse(this Person person)
    {
        return new(
            person.Id,
            person.Name,
            person.Surname,
            person.Gender,
            person.BirthDate,
            person.EmailAddress,
            person.PhoneNumber,
            person.HomeAddress,
            person.CountryId,
            person.Note
        );
    }

    public static Person ToPerson(this PersonAddRequest request)
    {
        return MapRequestToPerson(request);
    }

    public static Person ToPerson(this PersonEditRequest request)
    {
        return MapRequestToPerson(request);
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
