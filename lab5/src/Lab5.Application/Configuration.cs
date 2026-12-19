using Lab5.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Lab5.Application;

public static class Configuration
{
    extension (IServiceCollection serviceCollection)
    {
        public IServiceCollection ConfigureApp(IConfiguration configuration)
        {
            serviceCollection.AddTransient<SatelliteService>();
            serviceCollection.AddTransient<GroundStationService>();
            serviceCollection.AddMediatr();
            serviceCollection.AddSingleton<InitData>();

            serviceCollection.AddOptions<InitDataSetup>().BindConfiguration("InitDataSetup");

            return serviceCollection;
        }

        public IServiceCollection AddMediatr()
            => serviceCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
    }
}

public sealed class InitDataSetup
{
    public int CountTelemetry { get; set; }
    public int CountSeansePerDay { get; set; }
    public int CountSeanseTimeInMinutes { get; set; }
    public int CountEvent { get; set; }
    public int StartDayBeforeNow { get; set; }
}
