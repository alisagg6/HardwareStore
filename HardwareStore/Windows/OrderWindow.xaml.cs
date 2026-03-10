using System;
using System.Linq;
using System.Windows;
using HardwareStore.db;
using System.Data.Entity;

namespace HardwareStore.Windows
{
    public partial class OrderWindow : Window
    {
        private Orders _order;
        private bool _isAdminMode;

        public OrderWindow(Orders order)
        {
            InitializeComponent();
            _order = order;
            _isAdminMode = Application.Current.Windows.OfType<MainWindow>()
                .FirstOrDefault()?.MainFrame.Content is Pages.AdminPage;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загрузка статусов
                StatusComboBox.ItemsSource = Connect.connect.OrderStatuses.ToList();
                StatusComboBox.DisplayMemberPath = "StatusName";
                StatusComboBox.SelectedValuePath = "StatusID";

                // Информация о заказе
                TitleText.Text = $"Заказ №{_order.OrderID}";

                // ИСПРАВЛЕНО: используем String.Format для форматирования даты
                OrderDateText.Text = string.Format("{0:dd.MM.yyyy HH:mm}", _order.OrderDate);

                StatusComboBox.SelectedValue = _order.StatusID;

                // Информация о клиенте
                if (_order.Users != null)
                {
                    ClientNameText.Text = $"{_order.Users.LastName} {_order.Users.FirstName}";
                    ClientEmailText.Text = _order.Users.Email;
                    ClientPhoneText.Text = _order.Users.Phone ?? "Не указан";
                }

                // Адрес доставки
                AddressText.Text = _order.ShippingAddress ?? "Не указан";

                // Товары в заказе
                var orderDetails = Connect.connect.OrderDetails
                    .Include(od => od.Products)
                    .Where(od => od.OrderID == _order.OrderID)
                    .Select(od => new
                    {
                        od.Products.ProductName,
                        od.Quantity,
                        od.PriceAtPurchase,
                        Total = od.Quantity * od.PriceAtPurchase
                    })
                    .ToList();

                OrderDetailsGrid.ItemsSource = orderDetails;

                // Итоговая сумма - ИСПРАВЛЕНО
                TotalAmountText.Text = string.Format("{0:C}", _order.TotalAmount);

                // Настройка видимости кнопок
                SaveButton.Visibility = _isAdminMode ? Visibility.Visible : Visibility.Collapsed;
                StatusComboBox.IsEnabled = _isAdminMode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (StatusComboBox.SelectedValue != null)
                {
                    int newStatusId = (int)StatusComboBox.SelectedValue;

                    if (_order.StatusID != newStatusId)
                    {
                        _order.StatusID = newStatusId;
                        Connect.connect.SaveChanges();

                        MessageBox.Show("Статус заказа обновлен!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);

                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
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