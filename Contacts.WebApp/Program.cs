using Microsoft.EntityFrameworkCore;
using Contacts.DataAccess;
using Contacts.Services;
using Contacts.ServiceContracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.Configure<RouteOptions>(o => o.LowercaseUrls = true);

builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<IPeopleService, PeopleService>();

builder.Services.AddDbContext<ContactsDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/home"));

app.Run();
