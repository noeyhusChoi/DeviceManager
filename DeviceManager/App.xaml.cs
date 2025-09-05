using System.Configuration;
using System.Data;
using System.Windows;
using Device.Bootstrap;

namespace Device
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private Device.Bootstrap.Bootstrapper _bootstrapper;

        protected override void OnStartup(StartupEventArgs e)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            base.OnStartup(e);

            _bootstrapper = new Bootstrapper();
            _bootstrapper.OnStart();
        }

    }

}
