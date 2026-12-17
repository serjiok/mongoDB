using Lab5.Database.Interfaces;
using Lab5.Database.Models;
using Lab5.Database.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab5.Database
{
    public static class Configuration
    {
        extension (IServiceCollection serviceCollection)
        {
            public IServiceCollection ConfigureMongoDB(IConfiguration configuration)
            {
                var connectionString = configuration.GetSection("MongoDbSettings:ConnectionString").Value ?? throw new NullReferenceException();
                var databaseName = configuration.GetSection("MongoDbSettings:DatabaseName").Value ?? throw new NullReferenceException();

                serviceCollection.AddDbContext<ContextDB>(options => options.UseMongoDB(connectionString, databaseName), ServiceLifetime.Transient);
                serviceCollection.AddTransient<IRead<ObjectId, Satelite>, SateliteRepository>();
                serviceCollection.AddTransient<IWrite<ObjectId, Satelite>, SateliteRepository>();
                serviceCollection.AddTransient<IRead<ObjectId, GroundStation>, GroundStationRepository>();
                serviceCollection.AddTransient<IWrite<ObjectId, GroundStation>, GroundStationRepository>();

                return serviceCollection;
            }
        }
    }
}
