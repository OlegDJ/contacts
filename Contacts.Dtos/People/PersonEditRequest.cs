using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos.People;

public record PersonEditRequest : PersonRequest
{
    [Required]
    public required Guid Id { get; init; }
}
