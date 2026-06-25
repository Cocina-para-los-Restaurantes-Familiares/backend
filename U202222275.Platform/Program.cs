using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using U202222275.Platform.Dealership.Application.Internal.CommandServices;
using U202222275.Platform.Dealership.Application.Internal.QueryServices;
using U202222275.Platform.Dealership.Application.Services;
using U202222275.Platform.Dealership.Domain.Repositories;
using U202222275.Platform.Dealership.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using U202222275.Platform.Shared.Domain.Repositories;
using U202222275.Platform.Shared.Infrastructure.Interfaces.ASP.Configuration;
using U202222275.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using U202222275.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using U202222275.Platform.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using U202222275.Platform.Shared.Resources;
using U202222275.Platform.Shared.Resources.Errors;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

// Add localization
builder.Services.AddLocalization(options => options.ResourcesPath = "Shared/Resources");

builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();

builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Napoleon Dealership API",
        Version = "v1",
        Description = "RESTful API for managing Napoleon dealers.",
        Contact = new OpenApiContact
        {
            Name = "Guillermo Howard Robles",
            Email = "u202222275@upc.edu.pe"
        }
    });
    options.EnableAnnotations();
});

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// Inject Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Dealership Context
builder.Services.AddScoped<IDealerRepository, DealerRepository>();
builder.Services.AddScoped<IDealerCommandService, DealerCommandService>();
builder.Services.AddScoped<IDealerQueryService, DealerQueryService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

// Configure localization
var supportedCultures = new[] { "en", "es" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);
app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();