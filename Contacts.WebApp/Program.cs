using Microsoft.EntityFrameworkCore;
using Contacts.Services;
using Contacts.ServiceContracts;
using Contacts.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.Configure<RouteOptions>(o => o.LowercaseUrls = true);

builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<IPeopleService, PeopleService>();

builder.Services.AddDbContext<ContactsDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

if (builder.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/home"));

app.Run();
