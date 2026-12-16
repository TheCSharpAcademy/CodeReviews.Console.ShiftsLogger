using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ShitfsLogger.Console.Clients;
using ShitfsLogger.Console.UI;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient<IShiftLoggerClient, ShiftsLoggerClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5134/api/");
});

builder.Services.AddTransient<MenuHandler>();

using var host = builder.Build();

var app = host.Services.GetRequiredService<MenuHandler>();
await app.RunAsync();