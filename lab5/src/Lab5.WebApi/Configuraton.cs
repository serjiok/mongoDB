using Lab5.Application;
using Lab5.Database;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MongoDB.Bson;
using NLog.Extensions.Logging;
using System.Text;

namespace Lab5.WebApi;

internal static class Configuraton
{
    extension(IConfiguration configuration)
    {
        public string ISSUER => configuration["Jwt:ISSUER"] ?? throw new NullReferenceException("ISSUER not found");
        public string AUDIENCE => configuration["Jwt:AUDIENCE"] ?? throw new NullReferenceException("AUDIENCE not found");
        public string SECRETKEY => configuration["Jwt:SECRETKEY"] ?? throw new NullReferenceException("SECRETKEY not found");
    }

    extension (IServiceCollection serviceCollection)
    {
        public IServiceCollection ConfigureWebApp(IConfiguration configuration)
        {
            serviceCollection.UseSwagger();
            serviceCollection.UseJwtAuthorization(configuration);
            serviceCollection.UseMapper();

            serviceCollection.ConfigureMongoDB(configuration);
            serviceCollection.ConfigureApp(configuration);

            return serviceCollection;
        }
             

        public IServiceCollection UseJwtAuthorization(IConfiguration configuration)
        {
            serviceCollection.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration.ISSUER,
                    ValidateAudience = true,
                    ValidAudience = configuration.AUDIENCE,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.SECRETKEY)),
                    ValidateIssuerSigningKey = true,
                };
            });
            return serviceCollection;
        }

        public IServiceCollection UseSwagger()
        {
            //http://localhost:8080/swagger/index.html
            serviceCollection.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT",
                    Description = "Put **_ONLY_** your JWT Bearer token, format: Bearer token",
                });

                options.AddSecurityRequirement((document) => new OpenApiSecurityRequirement()
                {
                    [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
                });
            });

            return serviceCollection;
        }

        public IServiceCollection UseNlog()
        {
            return serviceCollection.AddLogging(o =>
            {
                o.ClearProviders();
                o.AddNLog();
            });
        }

        public IServiceCollection UseMapper()
        {
            serviceCollection.AddSingleton(o =>
            {
                var config = new TypeAdapterConfig();
                new ConfigMapster().Register(config);
                return config;
            }).AddScoped<IMapper, ServiceMapper>();
            return serviceCollection;
        }
    }
}

internal class ConfigMapster : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ObjectId, string>().MapWith(src => src.ToString());
        config.NewConfig<string, ObjectId>().MapWith(src => ParseObjectId(src));

        config.NewConfig<Database.Models.Satellite, Application.Models.Satellite>().TwoWays();
        config.NewConfig<Database.Models.Satellite, Application.Models.SatellitePatch>().TwoWays();
        config.NewConfig<Database.Models.Satellite, Application.Models.SatellitePut>().TwoWays();

        config.NewConfig<Database.Models.GroundStation, Application.Models.GroundStation>().TwoWays();
        config.NewConfig<Database.Models.Telemetry, Application.Models.TemperatureGraph>();
    }

    private static ObjectId ParseObjectId(string? src)
    {
        var result = ObjectId.TryParse(src, out var id)
            ? id
            : ObjectId.GenerateNewId(); // или ObjectId.Empty
        return result;
    }
}