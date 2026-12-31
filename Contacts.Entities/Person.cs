using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Contacts.Entities;

public class Person
{
    [Key]
    public Guid Id { get; set; }

    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(100)]
    public string? Surname { get; set; }

    [MaxLength(20)]
    public string? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    [MaxLength(254)]
    public string? EmailAddress { get; set; }

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [MaxLength(200)]
    public string? HomeAddress { get; set; }

    public Guid? CountryId { get; set; }

    [ForeignKey("CountryId")]
    public virtual Country? Country { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
