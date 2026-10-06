using Core.Hash;
using DALPostgresSQL;
using DALRedis;
using FluentValidation.AspNetCore;
using Hash;
using Microsoft.EntityFrameworkCore;
using Applications;
using Core.Models;
using DALS3;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetSection("Npgsql:ConnectionString").Value));

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddS3Storage(builder.Configuration);
builder.Services.AddScoped<IArgon2Hasher, Argon2Hasher>();
builder.Services.AddSingleton<AppRedisContext>();

builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IProjectsService, ProjectService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",
        builder => builder.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
