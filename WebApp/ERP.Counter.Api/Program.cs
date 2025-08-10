using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using ERP.Counter.DataConnect;
using ERP.Base;
using ERP.Counter.Repo;
using ERP.Counter.Service;
using ERP.DataModel;
using ERP.Counter.Api;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using StackExchange.Redis;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string msSqlConnString = builder.Configuration["MssqlConn"] ?? "";

builder.Services.AddDbContext<CounterContext>(options =>
{
    options.UseSqlServer(
        msSqlConnString,
        d => { d.MigrationsHistoryTable("__EFMigrationsHistory", "Counter"); }
    );
});

builder.Services.AddControllers();

// Inject dependencies
builder.Services.CounterDependencyInjection();


var app = builder.Build();

// app.AutoUpdateDb<CounterContext>();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
