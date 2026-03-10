using System.Windows;
using System.Windows.Controls;
using HardwareStore.Pages;

namespace HardwareStore
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // По умолчанию показываем страницу товаров
            MainFrame.Navigate(new ProductsPage());
            UpdateUI();
        }

        // Обновление интерфейса в зависимости от авторизации
        public void UpdateUI()
        {
            if (App.CurrentUser != null)
            {
                // Пользователь авторизован
                UserInfoText.Text = $"{App.CurrentUser.FirstName} {App.CurrentUser.LastName}";
                LoginButton.Visibility = Visibility.Collapsed;
                LogoutButton.Visibility = Visibility.Visible;

                // Показываем кнопку администрирования только для администраторов
                if (App.CurrentUser.Roles != null)
                {
                    AdminButton.Visibility = App.CurrentUser.Roles.RoleName == "Администратор" ?
                                            Visibility.Visible : Visibility.Collapsed;
                }
            }
            else
            {
                // Гость
                UserInfoText.Text = "Гость";
                LoginButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Collapsed;
                AdminButton.Visibility = Visibility.Collapsed;
            }
        }

        // Навигация по страницам
        private void Products_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new ProductsPage());

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                var result = MessageBox.Show("Для просмотра корзины необходимо войти в систему.\nХотите перейти на страницу входа?",
                                            "Внимание",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                    MainFrame.Navigate(new LoginPage());
                return;
            }
            MainFrame.Navigate(new CartPage());
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                var result = MessageBox.Show("Для просмотра заказов необходимо войти в систему.\nХотите перейти на страницу входа?",
                                            "Внимание",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                    MainFrame.Navigate(new LoginPage());
                return;
            }
            MainFrame.Navigate(new OrdersPage());
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser?.Roles?.RoleName == "Администратор")
                MainFrame.Navigate(new AdminPage());
            else
                MessageBox.Show("У вас нет прав доступа к этой странице!", "Доступ запрещен",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Login_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new LoginPage());

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?",
                                        "Подтверждение",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.CurrentUser = null;
                UpdateUI();
                MainFrame.Navigate(new ProductsPage());
                MessageBox.Show("Вы успешно вышли из системы", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}