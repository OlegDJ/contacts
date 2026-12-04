using Contacts.Dtos.Enums;

namespace Contacts.Dtos.People;

public record PersonResponse(
    Guid Id,
    string Name,
    string? Surname,
    Gender? Gender,
    DateOnly? BirthDate,
    string? EmailAddress,
    string? PhoneNumber,
    string? HomeAddress,
    Guid? CountryId,
    string? Note
);
