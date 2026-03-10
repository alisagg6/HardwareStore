using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HardwareStore.db;

namespace HardwareStore.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем данные из формы
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;
            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();

            // Валидация
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                ShowError("Заполните все обязательные поля!");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowError("Введите корректный email!");
                return;
            }

            if (password.Length < 6)
            {
                ShowError("Пароль должен содержать минимум 6 символов!");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Пароли не совпадают!");
                return;
            }

            try
            {
                // Проверка на существующий email
                if (Connect.connect.Users.Any(u => u.Email == email))
                {
                    ShowError("Пользователь с таким email уже существует!");
                    return;
                }

                // Получаем роль "Клиент" (обычно RoleID = 3)
                var clientRole = Connect.connect.Roles.FirstOrDefault(r => r.RoleName == "Клиент");
                if (clientRole == null)
                {
                    ShowError("Ошибка: роль 'Клиент' не найдена!");
                    return;
                }

                // Создание нового пользователя
                var newUser = new Users
                {
                    Email = email,
                    PasswordHash = password, // В реальном проекте нужно хешировать!
                    FirstName = firstName,
                    LastName = lastName,
                    Phone = string.IsNullOrEmpty(phone) ? null : phone,
                    RoleID = clientRole.RoleID,
                    IsActive = true,
                    RegistrationDate = DateTime.Now
                };

                // Сохраняем в БД
                Connect.connect.Users.Add(newUser);
                Connect.connect.SaveChanges();

                ShowSuccess("Регистрация прошла успешно!");

                // Переходим на страницу входа
                NavigationService?.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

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

        private void LoginLink_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }

        private void BackToProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ProductsPage());
        }
    }
}