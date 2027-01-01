using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace DailyToDo.PersistandDB;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistandDB(
        this IServiceCollection services,
        MongoDbSettings settings)
    {
        services.AddSingleton(settings);
        services.AddSingleton<IMongoClient>(_ => new MongoClient(settings.ConnectionString));
        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IMongoClient>().GetDatabase(settings.DatabaseName));
        services.AddSingleton<TodoStore>();
        return services;
    }
}
