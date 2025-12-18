using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NicheTranferUtility;
using System;
using System.IO;
using System.Windows;


namespace NicheTranferUtility
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {


        public static IConfiguration? Configuration { get; private set; }
        public static IServiceProvider? ServiceProvider { get; private set; }
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Build configuration (read appsettings.json)
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            // Setup DI container
            var services = new ServiceCollection();

            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            // Example: resolve main window
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Register configuration
         
            services.AddSingleton<IConfiguration>(Configuration);

            // Register repositories
            services.AddTransient<IProductRepository, ProductRepository>();
            //services.AddTransient<IOrderRepository, OrderRepository>();

            // Register your main window
            services.AddTransient<MainWindow>();
        }
    }

}
