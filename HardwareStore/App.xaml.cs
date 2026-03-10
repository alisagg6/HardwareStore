using System.Windows;
using HardwareStore.db;

namespace HardwareStore
{
    public partial class App : Application
    {
        // Текущий пользователь (глобальная переменная)
        public static Users CurrentUser { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Проверка подключения к БД при запуске
            try
            {
                if (!Connect.connect.Database.Exists())
                {
                    MessageBox.Show("База данных не найдена! Проверьте подключение.",
                                  "Ошибка",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    Shutdown();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}