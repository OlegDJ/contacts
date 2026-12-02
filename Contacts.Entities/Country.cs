using System.ComponentModel.DataAnnotations;

namespace Contacts.Entities;

public class Country
{
    [Key]
    public Guid Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(5)]
    public string? PhoneCode { get; set; }
}
