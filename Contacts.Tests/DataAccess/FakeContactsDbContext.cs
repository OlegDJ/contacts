// This file was written with the assistance of an AI model.

using Microsoft.EntityFrameworkCore;
using Contacts.DataAccess;

namespace Contacts.Tests.DataAccess;

/// <summary>Excludes mock data seeding from contacts DB context.</summary>
public class FakeContactsDbContext(DbContextOptions options) : ContactsDbContext(options)
{
    protected override void SeedMockData(ModelBuilder modelBuilder) { }
}
