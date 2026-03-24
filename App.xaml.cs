using _11._1Books.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace _11._1Books
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider provider;
        public App()
        {
            ServiceCollection services = new ServiceCollection();
            services.AddDbContext<BookContext>(options =>
            {
                options.UseSqlite("Data Source=books.db");
            });
            services.AddSingleton<Services.ICRUD, Services.CRUD>();
            services.AddSingleton<MainWindow>();

            provider = services.BuildServiceProvider();
        }

        private void OnStartup(object sender, StartupEventArgs e)
        {
            var mainWindow = provider.GetService<MainWindow>();
            mainWindow.Show();
        }
    }

}
