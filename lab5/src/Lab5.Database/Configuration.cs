using Lab5.Database.Interfaces;
using Lab5.Database.Models;
using Lab5.Database.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Lab5.Database;

public static class Configuration
{
    extension (IServiceCollection serviceCollection)
    {
        public IServiceCollection ConfigureMongoDB(IConfiguration configuration)
        {
            var connectionString = configuration.GetSection("MongoDbSettings:ConnectionString").Value ?? throw new NullReferenceException();
            var databaseName = configuration.GetSection("MongoDbSettings:DatabaseName").Value ?? throw new NullReferenceException();

            serviceCollection.AddDbContext<ContextDB>(options => options.UseMongoDB(connectionString, databaseName), ServiceLifetime.Transient);
            serviceCollection.AddTransient<IRead<ObjectId, Satellite>, SatelliteRepository>();
            serviceCollection.AddTransient<IWrite<ObjectId, Satellite>, SatelliteRepository>();
            serviceCollection.AddTransient<IRead<ObjectId, GroundStation>, GroundStationRepository>();
            serviceCollection.AddTransient<IWrite<ObjectId, GroundStation>, GroundStationRepository>();
            serviceCollection.AddTransient<IMongoClient>(_ =>
            {
                return new MongoClient(connectionString);
            });
            serviceCollection.AddTransient<IMongoDatabase>(s =>
            {
                var client = s.GetRequiredService<IMongoClient>();
                return client.GetDatabase(databaseName);
            });

            return serviceCollection;
        }
    }
}
