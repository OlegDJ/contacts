using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Contacts.DataAccess;
using Contacts.DataAccess.MockData;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Validation;
using Contacts.Entities;
using Contacts.ServiceContracts;
using Contacts.Services.Extensions;

namespace Contacts.Services;

public class CountriesService(ContactsDbContext db) : ICountriesService
{
    private readonly ContactsDbContext _db = db;

    public async Task<CountryResponse?> GetCountryById(Guid id)
    {
        Country? country = await _db.Country.FindAsync(id);
        return country?.ToCountryResponse();
    }

    public async Task<List<CountryResponse>> GetAllCountries() =>
        await _db.Country.Select(c => c.ToCountryResponse()).ToListAsync();

    public async Task<CountryResponse?> AddCountry(CountryAddRequest request)
    {
        ValidationHelper.ValidateModel(request);

#pragma warning disable CA1862
        if (await _db.Country.AnyAsync(c =>
            c.Name.ToLower() == request.Name.Trim().ToLower()
        ))
            return null;
#pragma warning restore CA1862

        Country country = request.ToCountry();

        _db.Country.Add(country);

        await _db.SaveChangesAsync();

        return country.ToCountryResponse();
    }

    public async Task<CountryResponse?> EditCountry(CountryEditRequest request)
    {
        ValidationHelper.ValidateModel(request);

#pragma warning disable CA1862
        if (await _db.Country.AnyAsync(c =>
            c.Id != request.Id &&
            c.Name.ToLower() == request.Name.Trim().ToLower()
        ))
            return null;
#pragma warning restore CA1862

        Country? country = await _db.Country.FindAsync(request.Id);
        if (country == null) return null;

        _db.Entry(country).CurrentValues.SetValues(request.ToCountry());

        await _db.SaveChangesAsync();

        return country.ToCountryResponse();
    }

    public async Task<bool> DeleteCountry(Guid id)
    {
        Country? country = await _db.Country.FindAsync(id);
        if (country == null) return false;

        _db.Country.Remove(country);

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task ResetMockData()
    {
        using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync();

        await _db.Country.ExecuteDeleteAsync();

        _db.Country.AddRange(JsonParser.GetCountry());

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();
    }
}
