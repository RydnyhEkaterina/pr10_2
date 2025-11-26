using System;
using System.Windows;

namespace pr7
{
    static class ThemeHelper
    {
        private static bool _isDarkTheme = false;

        public static void ApplyTheme(bool isDarkTheme)
        {
            try
            {
                _isDarkTheme = isDarkTheme;

                // Очищаем ресурсы
                Application.Current.Resources.MergedDictionaries.Clear();

                if (isDarkTheme)
                {
                    // Темная тема
                    Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                    {
                        Source = new Uri("themes/DarkColors.xaml", UriKind.Relative)
                    });
                    Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                    {
                        Source = new Uri("themes/DarkTheme.xaml", UriKind.Relative)
                    });
                }
                else
                {
                    // Светлая тема
                    Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                    {
                        Source = new Uri("themes/DefaultColors.xaml", UriKind.Relative)
                    });
                    Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                    {
                        Source = new Uri("themes/DefaultTheme.xaml", UriKind.Relative)
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке темы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void Toggle()
        {
            ApplyTheme(!_isDarkTheme);
        }
    }
}