using DotNetEnv;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Infrastructure.Email;
using Golazo.Backend.Infrastructure.WebSockets;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Infrastructure.Authentication;
using Golazo.Backend.Infrastructure.Settings;
using Golazo.Backend.Infrastructure.Persistence;
using Golazo.Backend.Infrastructure.Persistence.Options;
using Golazo.Backend.Infrastructure.Persistence.Seeds;
using Golazo.Backend.Presentation.Controllers;
using Golazo.Backend.Presentation.Extensions;
using Golazo.Backend.Presentation.Middlewares;
using Golazo.Backend.Runtime.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

#region Environment Variable

Env.Load();
builder.Configuration.AddEnvironmentVariables();

#endregion

#region App Settings & Configuration

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<PostgresSettings>(builder.Configuration.GetSection("Postgres"));
builder.Services.Configure<FrontendSettings>(builder.Configuration.GetSection("Frontend"));

#endregion

#region Serilog

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .Enrich.WithCorrelationId()
    .WriteTo.Async(a => a.Console(
    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [RequestId: {CorrelationId}] {Message:lj}{NewLine}{Exception}")
    )
    .WriteTo.Async(a => a.File(
    $"logs/{DateTime.Now.ToString("yyyy-MM-dd")}.txt",
    rollingInterval: RollingInterval.Day,
    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [RequestId: {CorrelationId}] {Message:lj}{NewLine}{Exception}"),
    blockWhenFull: true
    )
    .CreateLogger();

builder.Host.UseSerilog();

#endregion

builder.Services.RegisterApiVersioning();

builder.Services.RegisterUseCases();
builder.Services.RegisterRepositories();
builder.Services.RegisterServices();

builder.Services.RegisterIdentity();

builder.Services.RegisterMappingProfiles();
builder.Services.RegisterSeeder();

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? throw new Exception("Jwt Settings are missing");
builder.Services.RegisterAuthentication(jwtSettings);

# region Configure Database

var postgreSettings = builder.Configuration.GetSection("Postgres").Get<PostgresSettings>() ?? throw new Exception("Postgres Settings are missing");
string connectionString = $"Host={postgreSettings.Host};Port={postgreSettings.Port};Database={postgreSettings.DB};Username={postgreSettings.User};Password={postgreSettings.Password}";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString,
    npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(5); // retry 5 times
        npgsqlOptions.CommandTimeout(180);
    }));
#endregion

# region Register Controllers
builder.Services.AddControllers()
    .AddXmlSerializerFormatters()
    .AddApiErrorResponses()
    .AddApplicationPart(typeof(AuthController).GetTypeInfo().Assembly)
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

#endregion

# region  Configure Swagger Documentation

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v-all", new OpenApiInfo
    {
        Title = "Golazo",
        Version = "v-all"
    });
    options.OperationFilter<AuthorizeCheckOperationFilter>();
    options.UseOneOfForPolymorphism();

    options.DocInclusionPredicate((docName, apiDesc) => true);
    var presentationXml = $"{typeof(AuthController).Assembly.GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, presentationXml));
});

#endregion

#region CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
});

#endregion

var app = builder.Build();

#region Sockets

app.UseWebSockets();

//app.Map("/api/seats/live", async context =>
app.MapWhen(
    ctx => ctx.Request.Path.StartsWithSegments("/api/seats/live"),
    wsApp =>
    {
        wsApp.UseWebSockets();
        wsApp.Run(async ctx =>
        {
            var handler = ctx.RequestServices.GetRequiredService<IGetMatchSeatsWebSocketHandler>();
            await handler.HandleAsync(ctx);
        });
    });

var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStopping.Register(async () =>
{
    await CustomWebSocketManager.CloseAllAsync();
});

#endregion

#region Apply Migration Automatically

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

#endregion

#region Seed database
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.ExecuteAsync();
}
#endregion

#region Request Pipeline 

app.UseSerilogRequestLogging();

//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v-all/swagger.json", "Golazo");
});
//}

app.UseApiStatusCodePages();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();
