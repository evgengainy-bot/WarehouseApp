using System.Windows;
using MyWarehouse.Models;

namespace MyWarehouse
{
    public partial class App : Application
    {
        public static AppContext AppContext { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            AppContext = new AppContext();
        }
    }
}