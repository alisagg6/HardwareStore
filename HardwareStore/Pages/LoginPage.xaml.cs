using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HardwareStore.db;

namespace HardwareStore.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Валидация
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Заполните все поля!");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowError("Введите корректный email!");
                return;
            }

            try
            {
                // Поиск пользователя в БД
                var user = Connect.connect.Users
                    .FirstOrDefault(u => u.Email == email &&
                                         u.PasswordHash == password &&
                                         u.IsActive == true);

                if (user != null)
                {
                    // Сохраняем пользователя в глобальной переменной
                    App.CurrentUser = user;

                    ShowSuccess($"Добро пожаловать, {user.FirstName}!");

                    // Обновляем интерфейс главного окна
                    var mainWindow = Application.Current.MainWindow as MainWindow;
                    mainWindow?.UpdateUI();

                    // Переходим на страницу товаров
                    NavigationService?.Navigate(new ProductsPage());
                }
                else
                {
                    ShowError("Неверный email или пароль!");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        // Валидация email
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Переход на страницу регистрации
        private void RegisterLink_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            NavigationService?.Navigate(new RegisterPage());
        }

        // Возврат к товарам
        private void BackToProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ProductsPage());
        }
    }
}