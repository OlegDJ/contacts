// This file was written with the assistance of an AI model.

using Microsoft.EntityFrameworkCore;
using Contacts.Entities;

namespace Contacts.Tests.Database;

/// <summary>Excludes mock data seeding from contacts DB context.</summary>
public class TestContactsDbContext(DbContextOptions options) : ContactsDbContext(options)
{
    protected override void SeedMockData(ModelBuilder modelBuilder) { }
}
