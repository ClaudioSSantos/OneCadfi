using Microsoft.EntityFrameworkCore;
using OneCadfi.Data;
using OneCadfi.Infrastructure.Repositories;
using OneCadfi.Infrastructure.Repositories.Interfaces;
using OneCadfi.Infrastructure.Repositories.Interfaces.Satelites;
using OneCadfi.Infrastructure.Repositories.Satelites;
using OneCadfi.Services.Interfaces.GetOne;
using OneCadfi.Services.Interfaces.Import;
using OneCadfi.Services.Services.GetOne;
using OneCadfi.Services.Services.Import;
using Serilog;
using System.Text;

// Registra encodings legacy, incluindo 1252
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

// Configuração do ApplicationDbContext com PostgreSQL
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configuração do Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddHealthChecks();

builder.Services.AddControllers();

builder.Services.AddScoped<ICadfiRepository, CadfiRepository>();
builder.Services.AddScoped<IConteudoRepository, ConteudoRepository>();
builder.Services.AddScoped<IFalhaRepository, FalhaRepository>();
builder.Services.AddScoped<IIgnoradoRepository, IgnoradoRepository>();
builder.Services.AddScoped<IRegistroClasseRepository, RegistroClasseRepository>();
builder.Services.AddScoped<IRegistroFundoRepository, RegistroFundoRepository>();
builder.Services.AddScoped<IRegistroSubclasseRepository, RegistroSubclasseRepository>();
builder.Services.AddScoped<ILayoutRepository, LayoutRepository>();
builder.Services.AddScoped<ILayoutCampoRepository, LayoutCampoRepository>();

builder.Services.AddScoped<IFundoGetOneService, FundoGetOneService>();
builder.Services.AddScoped<ICadfiImportService, CadfiImportService>();
builder.Services.AddScoped<IConteudoImportService, ConteudoImportService>();
builder.Services.AddScoped<IRegistroFundoImportService, RegistroFundoImportService>();
builder.Services.AddScoped<IRegistroClasseImportService, RegistroClasseImportService>();
builder.Services.AddScoped<IRegistroSubclasseImportService, RegistroSubclasseImportService>();

builder.Services.AddScoped<ICadfiGetOneService, CadfiGetOneService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapHealthChecks("/health");

app.MapControllers();
app.Run();
