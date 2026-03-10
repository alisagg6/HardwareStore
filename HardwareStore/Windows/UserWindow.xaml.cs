using System;
using System.Windows;
using HardwareStore.db;

namespace HardwareStore.Windows
{
    public partial class UserWindow : Window
    {
        private Users _user;

        public UserWindow(Users user)
        {
            InitializeComponent();
            _user = user;
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                if (_user != null)
                {
                    TitleText.Text = $"Пользователь: {_user.FirstName} {_user.LastName}";
                    EmailText.Text = _user.Email;
                    FirstNameText.Text = _user.FirstName;
                    LastNameText.Text = _user.LastName;
                    PhoneText.Text = string.IsNullOrEmpty(_user.Phone) ? "Не указан" : _user.Phone;

                    // Исправлено: безопасная проверка роли
                    if (_user.Roles != null)
                    {
                        RoleText.Text = _user.Roles.RoleName;

                        // Меняем аватар в зависимости от роли
                        if (_user.Roles.RoleName == "Администратор")
                            AvatarText.Text = "👨‍💼";
                        else if (_user.Roles.RoleName == "Менеджер")
                            AvatarText.Text = "👨‍💻";
                        else
                            AvatarText.Text = "👤";
                    }
                    else
                    {
                        RoleText.Text = "Не указана";
                        AvatarText.Text = "👤";
                    }

                    // ИСПРАВЛЕНО: используем String.Format для форматирования даты
                    RegistrationDateText.Text = string.Format("{0:dd.MM.yyyy}", _user.RegistrationDate);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}