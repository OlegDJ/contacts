namespace Contacts.Dtos.People;

public record PersonResponse(
    Guid Id,
    string Name,
    string? Surname,
    string? Gender,
    DateOnly? BirthDate,
    string? EmailAddress,
    string? PhoneNumber,
    string? HomeAddress,
    Guid? CountryId,
    string? Note
);
