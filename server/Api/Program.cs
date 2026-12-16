using Api;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
using Service;
using Service.Security;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Database connection string is missing.");


var options = new DataOptions<AppDbConnection>(
    new DataOptions().UsePostgreSQL(connectionString));
builder.Services.AddScoped<AppDbConnection>(_ =>
    new AppDbConnection(options));

builder.Services.ConfigureDomainServices(builder.Configuration);
builder.Services.AddControllers();
//builder.Services.AddOpenApiDocument();
// maybe be replaced later 

builder.Services.AddOpenApiDocument(config =>
{
    config.AddSecurity("JWT", new NSwag.OpenApiSecurityScheme
    {
        Type = NSwag.OpenApiSecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    config.OperationProcessors.Add(
        new NSwag.Generation.Processors.Security.AspNetCoreOperationSecurityScopeProcessor("JWT"));
});
builder.Services.AddCors();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<MyExceptionHandler>();



var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbConnection>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    db.CreateTable<User>(tableOptions: TableOptions.CreateIfNotExists);
    db.CreateTable<HolidayRequest>(tableOptions: TableOptions.CreateIfNotExists);
    db.CreateTable<PublicHoliday>(tableOptions: TableOptions.CreateIfNotExists);
    db.CreateTable<RuleParameter>(tableOptions: TableOptions.CreateIfNotExists);
    db.CreateTable<Payout>(tableOptions: TableOptions.CreateIfNotExists);

    foreach (var parameter in HolidayRules.Defaults())
    {
        if (!db.RuleParameters.Any(p => p.Key == parameter.Key))
            db.Insert(parameter);
    }

    var adminPassword = builder.Configuration["Seed:AdminPassword"];
    if (!db.Users.Any() && adminPassword != null)
    {
        db.Insert(new User
        {
            UserId = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = hasher.HashAndSaltPassword(adminPassword),
            Role = Roles.Admin,
            EmploymentStart = DateTime.Today
        });
    }

    if (!db.PublicHolidays.Any())
    {
        var holidays = new Dictionary<string, string>
        {
            ["2026-01-01"] = "Nytårsdag", ["2026-04-02"] = "Skærtorsdag", ["2026-04-03"] = "Langfredag",
            ["2026-04-06"] = "2. påskedag", ["2026-05-14"] = "Kristi himmelfartsdag", ["2026-05-25"] = "2. pinsedag",
            ["2026-06-05"] = "Grundlovsdag", ["2026-12-24"] = "Juleaftensdag", ["2026-12-25"] = "1. juledag",
            ["2026-12-31"] = "Nytårsaftensdag",
            ["2027-01-01"] = "Nytårsdag", ["2027-03-25"] = "Skærtorsdag", ["2027-03-26"] = "Langfredag",
            ["2027-03-29"] = "2. påskedag", ["2027-05-06"] = "Kristi himmelfartsdag", ["2027-05-17"] = "2. pinsedag",
            ["2027-06-05"] = "Grundlovsdag", ["2027-12-24"] = "Juleaftensdag", ["2027-12-31"] = "Nytårsaftensdag"
        };
        foreach (var holiday in holidays)
        {
            db.Insert(new PublicHoliday
            {
                PublicHolidayId = Guid.NewGuid(),
                Date = DateTime.Parse(holiday.Key),
                Name = holiday.Value
            });
        }
    }
}

app.UseExceptionHandler();
app.UseCors(config => config.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin().SetIsOriginAllowed(_=>true));
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseOpenApi();
app.UseSwaggerUi();





app.Run();
