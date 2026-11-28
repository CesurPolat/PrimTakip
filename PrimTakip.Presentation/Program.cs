using PrimTakip.Application;
using PrimTakip.Infrastructure;
using PrimTakip.Infrastructure.Persistence.Seed;
using PrimTakip.Presentation.Services;

const string seedDemoFlag = "--seed-demo";
var seedDemo = args.Contains(seedDemoFlag, StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != seedDemoFlag).ToArray());

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("PrimTakip")
    ?? throw new InvalidOperationException("PrimTakip bağlantı dizesi bulunamadı.");
builder.Services.AddInfrastructure(connectionString);

builder.Services.AddSingleton<DemoEmployeeDirectory>();

var app = builder.Build();

if (seedDemo)
{
    await using var scope = app.Services.CreateAsyncScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DemoEmployeeSeeder>();
    var addedCount = await seeder.SeedAsync();
    Console.WriteLine($"Eklenen örnek personel sayısı: {addedCount}");
    return;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
