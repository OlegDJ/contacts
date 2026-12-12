using System.ComponentModel.DataAnnotations;
using Contacts.Dtos.Enums;
using Contacts.Dtos.Validation;

namespace Contacts.Dtos.People;

public abstract record PersonRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [StringLength(100)]
    public string? Surname { get; init; }

    [EnumDataType(typeof(Gender))]
    public Gender? Gender { get; init; }

    [PastDate]
    [DataType(DataType.Date)]
    public DateOnly? BirthDate { get; init; }

    [EmailAddress]
    [DataType(DataType.EmailAddress)]
    [StringLength(254)]
    public string? EmailAddress { get; init; }

    [Phone]
    [DataType(DataType.PhoneNumber)]
    [StringLength(20)]
    public string? PhoneNumber { get; init; }

    [StringLength(200)]
    public string? HomeAddress { get; init; }

    public Guid? CountryId { get; init; }

    [DataType(DataType.MultilineText)]
    [StringLength(500)]
    public string? Note { get; init; }
}
