using System.Globalization;
using WorkstationInventory.Data;

var builder = WebApplication.CreateBuilder(args);

var cultureInfo = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

builder.Services.AddRazorPages();
builder.Services.AddScoped<ComputerRepository>();

var app = builder.Build();

var connectionString = app.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=computers.db";
DatabaseInitializer.Initialize(connectionString);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
