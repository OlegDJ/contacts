// This file was written with the assistance of an AI model.

using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using AutoFixture;
using Contacts.DataAccess;

namespace Contacts.Tests.DataAccess;

public abstract class TestsBase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    private readonly DbContextOptions<ContactsDbContext> _options;

    protected TestsBase()
    {
        _connection.Open();

        _options = new DbContextOptionsBuilder<ContactsDbContext>()
            .UseSqlite(_connection)
            .Options;

        using ContactsDbContext db = CreateContext();
        db.Database.EnsureCreated();
    }

    protected IFixture Fixture { get; } = new Fixture().Customize(new FakeDataCustomization());

    protected ContactsDbContext CreateContext() => new FakeContactsDbContext(_options);

    /// <returns>
    /// Entity read through a new context, bypassing the services' tracked data.
    /// </returns>
    protected async Task<TEntity?> FindStored<TEntity>(Guid id) where TEntity : class
    {
        using ContactsDbContext db = CreateContext();
        return await db.FindAsync<TEntity>([id], TestContext.Current.CancellationToken);
    }

    public void Dispose()
    {
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
