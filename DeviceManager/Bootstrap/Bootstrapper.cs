using Microsoft.Extensions.DependencyInjection;
using Device.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Device.Bootstrap
{
    internal class Bootstrapper
    {
        public IServiceProvider _ServiceProvider { get; }

        public Bootstrapper()
        {
            var services = new ServiceCollection();

            services.AddSingleton<DeviceManager>();
            services.AddSingleton<MainViewModel>();

            _ServiceProvider = services.BuildServiceProvider();

        }

        public void OnStart()
        {
            var main = new MainWindow
            {
                DataContext = _ServiceProvider.GetRequiredService<MainViewModel>()
            };
            main.Show();
        }
    }
}
