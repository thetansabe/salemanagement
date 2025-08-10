using ERP.Base;
using ERP.DataModel;
using ERP.E00T.Api;
using ERP.E00T.DataConnect;
using ERP.E00T.Repo;
using ERP.E00T.Service;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

//Add services to the container.
var config = new ConfigurationBuilder()
              .SetBasePath(Directory.GetCurrentDirectory())
              .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
              .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
              .Build();

string erpConnectionString = config.GetConnectionString("ERP_db");
//string msSqlConnString = builder.Configuration["MssqlConn"] ?? "";

builder.Services.AddDbContext<E00TContext>(options =>
{
    options.UseSqlServer(
        erpConnectionString,
        d => { 
            d.MigrationsHistoryTable("__EFMigrationsHistory", "E00T");
            //d.MigrationsAssembly("ERP.E00T.DataConnect"); 
        }
    );
});

//string redisConnectionString = builder.Configuration["RedisConn"] ?? "";
string redisConnectionString = config.GetConnectionString("Identity_redis");

builder.Services.AddDataProtection()
                .PersistKeysToStackExchangeRedis(ConnectionMultiplexer.Connect(redisConnectionString))
                .SetApplicationName("unique");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme);

builder.Services.AddAuthorization(builder =>
{
    builder.AddPolicy("E00T_ALL", policy =>
    {
        policy.RequireAuthenticatedUser()
        .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
        .RequireClaim("role", "E00T MANAGER")
        .RequireClaim("role", "ALL");
    });

});

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Inject dependencies
builder.Services.E00TDependencyInjection();
builder.Services.AddCors((setup) =>
{
    setup.AddPolicy("default", (options) =>
    {
        options.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin();
    });
});
var app = builder.Build();

//app.AutoUpdateDb<E00TContext>();

app.UseCors(builder =>
        builder.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
};
app.UseCors("default");
app.UseAuthorization();

app.MapControllers();

app.Run();
