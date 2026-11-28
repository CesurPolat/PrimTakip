using PrimTakip.Application;
using PrimTakip.Infrastructure;
using PrimTakip.Infrastructure.Persistence.Seed;
using PrimTakip.Presentation.Services;

const string seedDemoFlag = "--seed-demo";
const string seedPaginationDemoFlag = "--seed-pagination-demo";
var seedDemo = args.Contains(seedDemoFlag, StringComparer.Ordinal);
var seedPaginationDemo = args.Contains(seedPaginationDemoFlag, StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args
    .Where(arg => arg != seedDemoFlag && arg != seedPaginationDemoFlag)
    .ToArray());

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<MonthlyBonusExcelExporter>();
builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("PrimTakip")
    ?? throw new InvalidOperationException("PrimTakip bağlantı dizesi bulunamadı.");
builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

if (seedDemo || seedPaginationDemo)
{
    await using var scope = app.Services.CreateAsyncScope();

    if (seedDemo)
    {
        var employeeSeeder = scope.ServiceProvider.GetRequiredService<DemoEmployeeSeeder>();
        var productionSeeder = scope.ServiceProvider.GetRequiredService<DemoProductionSeeder>();

        var employeesAdded = await employeeSeeder.SeedAsync();
        var productionsAdded = await productionSeeder.SeedAsync();

        Console.WriteLine($"Eklenen örnek personel sayısı: {employeesAdded}");
        Console.WriteLine($"Eklenen örnek üretim kaydı sayısı: {productionsAdded}");
    }

    if (seedPaginationDemo)
    {
        var paginationSeeder = scope.ServiceProvider.GetRequiredService<PaginationDemoSeeder>();
        var (employeesAdded, productionsAdded) = await paginationSeeder.SeedAsync();

        Console.WriteLine($"Eklenen sayfalama personeli: {employeesAdded}");
        Console.WriteLine($"Eklenen sayfalama üretim kaydı: {productionsAdded}");
    }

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
