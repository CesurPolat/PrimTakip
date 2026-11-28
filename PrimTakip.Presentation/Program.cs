using PrimTakip.Application;
using PrimTakip.Infrastructure;
using PrimTakip.Presentation.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("PrimTakip")
    ?? throw new InvalidOperationException("PrimTakip bağlantı dizesi bulunamadı.");
builder.Services.AddInfrastructure(connectionString);

builder.Services.AddSingleton<DemoEmployeeDirectory>();

var app = builder.Build();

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
