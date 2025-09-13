using Microsoft.Extensions.DependencyInjection;
using Library.Infrastructure.Data;
using Library.ApplicationCore;
using Microsoft.Extensions.Configuration;
using Library.Infrastructure.JsonData; // Add this import
using Microsoft.Extensions.Hosting;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appSettings.json")
            .Build();

        services.AddSingleton<IConfiguration>(configuration);

        services.AddScoped<IPatronRepository, JsonPatronRepository>();
        services.AddScoped<ILoanRepository, JsonLoanRepository>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddScoped<IPatronService, PatronService>();

        services.AddSingleton<JsonData>();
        services.AddSingleton<ConsoleApp>();
    });

var host = builder.Build();

var consoleApp = host.Services.GetRequiredService<ConsoleApp>();
consoleApp.Run().Wait();
