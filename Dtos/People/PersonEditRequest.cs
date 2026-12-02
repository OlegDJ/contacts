namespace Contacts.Dtos.People;

public record PersonEditRequest : PersonRequest
{
    public Guid Id { get; init; }
}
