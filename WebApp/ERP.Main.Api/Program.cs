using ERP.Base;
using ERP.Counter.Api;
using ERP.Counter.DataConnect;
using ERP.Counter.Repo;
using ERP.Counter.Service;
using ERP.DataModel;
using Microsoft.EntityFrameworkCore;
using ERP.E00T.Api;
using System;
using ERP.E00T.DataConnect;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// E00T
builder.Services.E00TDependencyInjection();

// Counter
builder.Services.CounterDependencyInjection();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
