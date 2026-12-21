using Contacts.Dtos.Enums;

namespace Contacts.Dtos.People;

public record PersonResponse
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public string? Surname { get; init; }

    public Gender? Gender { get; init; }

    public DateOnly? BirthDate { get; init; }

    public string? EmailAddress { get; init; }

    public string? PhoneNumber { get; init; }

    public string? HomeAddress { get; init; }

    public Guid? CountryId { get; init; }

    public string? Note { get; init; }
}
