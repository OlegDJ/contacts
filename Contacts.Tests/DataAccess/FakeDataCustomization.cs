// This file was written with the assistance of an AI model.

using AutoFixture;
using Contacts.Dtos.People;
using Contacts.Dtos.Countries;

namespace Contacts.Tests.DataAccess;

public class FakeDataCustomization : ICustomization
{
    public void Customize(IFixture fixture)
    {
        fixture.Customize<PersonAddRequest>(composer => composer
            .With(r => r.BirthDate, new DateOnly(1990, 5, 20))
            .With(r => r.EmailAddress, () => $"{Guid.NewGuid():N}@example.com")
            .With(r => r.PhoneNumber, () => $"+48 {Random.Shared.Next(100_000_000, 1_000_000_000)}")
            .Without(r => r.CountryId));

        fixture.Customize<CountryAddRequest>(composer => composer
            .With(r => r.PhoneCode, () => $"+{Random.Shared.Next(1, 1000)}"));
    }
}
