using System.Globalization;
using AirLoggerWeb.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    var m = options.ModelBindingMessageProvider;
    m.SetValueIsInvalidAccessor(v => $"Значение «{v}» недопустимо.");
    m.SetValueMustBeANumberAccessor(f => $"Поле «{f}» должно быть числом.");
    m.SetAttemptedValueIsInvalidAccessor((v, f) => $"Значение «{v}» недопустимо для поля «{f}».");
    m.SetMissingBindRequiredValueAccessor(f => $"Не указано значение поля «{f}».");
    m.SetValueMustNotBeNullAccessor(f => $"Поле «{f}» обязательно для заполнения.");
    m.SetUnknownValueIsInvalidAccessor(f => $"Для поля «{f}» указано недопустимое значение.");
    m.SetMissingKeyOrValueAccessor(() => "Необходимо указать значение.");
});

var connectionString = builder.Configuration.GetConnectionString("AirLogger")
    ?? throw new InvalidOperationException("В appsettings.json не задана строка подключения AirLogger.");

DbTableResolver.Load(connectionString);
builder.Services.AddDbContext<AirLoggerDbContext>(o => o.UseSqlServer(connectionString));

var app = builder.Build();

var ru = new CultureInfo("ru-RU");
CultureInfo.DefaultThreadCurrentCulture = ru;
CultureInfo.DefaultThreadCurrentUICulture = ru;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(ru),
    SupportedCultures = new List<CultureInfo> { ru },
    SupportedUICultures = new List<CultureInfo> { ru }
});

using (var scope = app.Services.CreateScope())
{
    var log = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AirLoggerDbContext>();
        db.Database.EnsureCreated();
        DbSeeder.Seed(db);
    }
    catch (Exception ex)
    {
        log.LogError(ex, "Не удалось подготовить базу данных AirLogger. Проверьте строку подключения в appsettings.json.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
