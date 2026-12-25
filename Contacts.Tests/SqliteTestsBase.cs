// This file was written with the assistance of an AI model.

using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Contacts.Entities;

namespace Contacts.Tests;

public abstract class SqliteTestsBase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    private readonly DbContextOptions<ContactsDbContext> _options;

    protected SqliteTestsBase()
    {
        _connection.Open();

        _options = new DbContextOptionsBuilder<ContactsDbContext>()
            .UseSqlite(_connection)
            .Options;

        using ContactsDbContext db = CreateContext();
        db.Database.EnsureCreated();
    }

    protected ContactsDbContext CreateContext() => new TestContactsDbContext(_options);

    public void Dispose()
    {
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
