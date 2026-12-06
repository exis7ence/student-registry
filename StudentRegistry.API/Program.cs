using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StudentRegistry.API;
using StudentRegistry.Domain.Contracts;
using StudentRegistry.Infrastructure.Data;
using StudentRegistry.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);
var configured = builder.Configuration.GetConnectionString("Catalog");
if (string.IsNullOrWhiteSpace(configured))
{
    var data = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
    Directory.CreateDirectory(data);
    configured = new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(data, "students.db"),
        ForeignKeys = true
    }.ToString();
}
else
{
    configured = new SqliteConnectionStringBuilder(configured) { ForeignKeys = true }.ToString();
}

builder.Services.AddDbContext<CatalogContext>(options => options.UseSqlite(configured));
builder.Services.AddScoped<ICatalogRepository<StudyGroupInput, StudyGroupView>, StudyGroupRepository>();
builder.Services.AddScoped<ICatalogRepository<StudentInput, StudentView>, StudentRepository>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers(options => options.Filters.Add<CatalogExceptionFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<CatalogContext>().Database.MigrateAsync();
}

await app.RunAsync();
