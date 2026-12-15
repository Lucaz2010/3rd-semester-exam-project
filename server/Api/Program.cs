using Api;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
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
builder.Services.AddOpenApiDocument();
builder.Services.AddCors();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<MyExceptionHandler>();
builder.Services.AddScoped<HolidayRequestService>();



var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbConnection>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    db.CreateTable<User>(tableOptions: TableOptions.CreateIfNotExists);

    var adminPassword = builder.Configuration["Seed:AdminPassword"];
    if (!db.Users.Any() && adminPassword != null)
    {
        db.Insert(new User
        {
            UserId = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = hasher.HashAndSaltPassword(adminPassword),
            Role = Roles.Admin
        });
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
