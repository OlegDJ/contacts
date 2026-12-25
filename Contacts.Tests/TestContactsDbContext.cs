// This file was written with the assistance of an AI model.

using Microsoft.EntityFrameworkCore;
using Contacts.Entities;

namespace Contacts.Tests;

public class TestContactsDbContext(DbContextOptions options) : ContactsDbContext(options)
{
    protected override void SeedMockData(ModelBuilder modelBuilder) { }
}
