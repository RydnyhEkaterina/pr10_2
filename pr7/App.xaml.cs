using System.Windows;

namespace pr7
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Убедитесь, что тема загружена при старте
            ThemeHelper.ApplyTheme(false); // Светлая тема по умолчанию
        }
    }
}