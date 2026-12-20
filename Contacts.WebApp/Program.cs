using Contacts.Services;
using Contacts.ServiceContracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.Configure<RouteOptions>(o => o.LowercaseUrls = true);

builder.Services.AddSingleton<ICountriesService, CountriesService>();
builder.Services.AddSingleton<IPeopleService, PeopleService>();

var app = builder.Build();

if (builder.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/home"));

app.Run();
