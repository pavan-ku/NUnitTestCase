using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Naava.Application;
using Naava.Application.Helpers;
using Naava.Application.Hubs;
using Naava.Core.Entities;
using Naava.Infrastructure.Context;
using Naava.Infrastructure.Helpers;
using Naava.WebAPI;
using Naava.WebAPI.Converter;
using Serilog;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//Serilog
//var logger = new LoggerConfiguration()
//   .ReadFrom.Configuration(builder.Configuration)
//   .Enrich.FromLogContext()
//   .CreateLogger();
Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.Debug()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .CreateBootstrapLogger();
builder.Logging.ClearProviders();
//builder.Logging.AddSerilog(logger);
builder.Services.AddApplicationInsightsTelemetry();

builder.Host.UseSerilog((context, services, loggerConfiguration) => loggerConfiguration
               .WriteTo.ApplicationInsights(
                 services.GetRequiredService<TelemetryConfiguration>(),
                 TelemetryConverter.Events));
//var keyVaultEndpoint = new Uri(builder?.Configuration["VaultUri"]);
//builder.Configuration.AddAzureKeyVault(keyVaultEndpoint, new DefaultAzureCredential());
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
Log.Information($"Connection String: {connectionString}");
builder.Services.AddLazyResolution();
builder.Services.AddHttpClient();
//builder.Services.AddDbContext<UserDbContext>(options =>
//    options.UseMySQL(connectionString));

#region Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers().AddJsonOptions(
               x =>
               {
                   x.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                   x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                   x.JsonSerializerOptions.MaxDepth = 0;
                   x.JsonSerializerOptions.Converters.Add(new TimeOnlyConverter());
                   x.JsonSerializerOptions.Converters.Add(new DateOnlyConverter());
               });
builder?.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<UserDbContext>()
           .AddDefaultUI()
            .AddDefaultTokenProviders();
builder?.Services.Configure<EmailConfig>(builder.Configuration.GetSection("MailSettings"));
builder.RegisterJwtSerilog();
builder.RegisterInterfaceServices();
builder.Services.AddDbContextFactory<UserDbContext>(options => options.UseMySQL(connectionString).EnableServiceProviderCaching().EnableThreadSafetyChecks().EnableDetailedErrors().UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking).EnableServiceProviderCaching());

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 290455552;
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartHeadersLengthLimit = int.MaxValue;
});
var dataConnectionString = builder.Configuration.GetConnectionString("WestCoastServer");
Log.Information($"Connection String: {dataConnectionString}");
builder.Services.AddDbContextFactory<DataContext>(options => options.UseMySQL(dataConnectionString).EnableServiceProviderCaching().EnableThreadSafetyChecks().EnableDetailedErrors().UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking).EnableServiceProviderCaching());
#endregion

var app = builder.Build();

app.Services.ApplyMigration();
// Configure the HTTP request
// .


app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseSerilogRequestLogging(
             );

var corurl = builder?.Configuration["CorsUrl"].ToString();
string[] origins = builder.Configuration["CorsUrl"].Split(';');

app.UseCors(x => x
.SetIsOriginAllowed(origin => true)
                .WithOrigins(origins)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .WithExposedHeaders("Content-Disposition")
                .AllowCredentials());

//app.UseAuthorization();
app.UseMiddleware<ErrorHandlerMiddleware>();
app.MapControllers();
app.MapHub<ChatHub>("/hubs/chat");
app.Run();