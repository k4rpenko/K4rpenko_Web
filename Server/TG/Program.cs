using Applications;
using Core.Models;
using Core.S3;
using DALMinio;
using DALPostgresSQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TG;
using TG.Actions;
using TG.logic;
using DALS3;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration["Npgsql:ConnectionString"] ?? throw new InvalidOperationException("Не налаштовано Npgsql:ConnectionString.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IProjectsService, ProjectService>();

builder.Services.AddS3Storage(builder.Configuration);

builder.Services.AddSingleton<ICommands, Сommands>();
builder.Services.AddSingleton<IHandle, Handle>();
builder.Services.AddSingleton<ISelect, Select>();
builder.Services.AddSingleton<IButtons, Buttons>();
builder.Services.AddSingleton<IDesign, Design>();

builder.Services.AddSingleton<IFileStorage, S3FileStorage>();

builder.Services.AddHostedService<TelegramBotService>();

using var host = builder.Build();
await host.RunAsync();