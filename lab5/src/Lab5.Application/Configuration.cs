using Lab5.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Lab5.Application;

public static class Configuration
{
    extension (IServiceCollection servicCollection)
    {
        public IServiceCollection ConfigureApp()
        {
            servicCollection.AddTransient<SateliteService>();
            servicCollection.AddTransient<GroundStationService>();
            servicCollection.AddMediatr();
            servicCollection.AddSingleton<InitData>();

            return servicCollection;
        }

        public IServiceCollection AddMediatr()
            => servicCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
    }
}