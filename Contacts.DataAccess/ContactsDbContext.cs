using Microsoft.EntityFrameworkCore;
using Contacts.DataAccess.MockData;
using Contacts.Entities;

namespace Contacts.DataAccess;

public class ContactsDbContext(DbContextOptions options) : DbContext(options)
{
    public virtual DbSet<Person> Person { get; set; }
    
    public virtual DbSet<Country> Country { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>().ToTable("country");
        
        modelBuilder.Entity<Person>().ToTable("person");

        modelBuilder.Entity<Country>().HasIndex(c => c.Name).IsUnique();

        modelBuilder.Entity<Person>()
            .HasOne(p => p.Country)
            .WithMany()
            .HasForeignKey(p => p.CountryId)
            .OnDelete(DeleteBehavior.SetNull);
        
        modelBuilder.Entity<Country>().Property(c => c.PhoneCode).IsUnicode(false);

        modelBuilder.Entity<Person>().Property(p => p.Gender).IsUnicode(false);
        modelBuilder.Entity<Person>().Property(p => p.PhoneNumber).IsUnicode(false);

        SeedMockData(modelBuilder);
    }

    protected virtual void SeedMockData(ModelBuilder modelBuilder)
    {
        List<Country> country = JsonParser.GetCountry();
        foreach (Country entry in country)
            modelBuilder.Entity<Country>().HasData(entry);

        List<Person> person = JsonParser.GetPerson();
        foreach (Person entry in person)
            modelBuilder.Entity<Person>().HasData(entry);
    }
}
