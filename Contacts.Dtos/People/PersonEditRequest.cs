namespace Contacts.Dtos.People;

public record PersonEditRequest : PersonRequest
{
    public required Guid Id { get; init; }
}
