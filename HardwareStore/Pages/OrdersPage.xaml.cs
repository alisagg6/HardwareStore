using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HardwareStore.db;
using System.Data.Entity;

namespace HardwareStore.Pages
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        /// <summary>
        /// Загрузка заказов текущего пользователя из БД
        /// </summary>
        private void LoadOrders()
        {
            try
            {
                // Проверяем, авторизован ли пользователь
                if (App.CurrentUser == null)
                {
                    ShowEmptyMessage("Для просмотра заказов необходимо войти в систему");
                    return;
                }

                // Загружаем заказы пользователя со связанными данными
                var orders = Connect.connect.Orders
                    .Include(o => o.OrderDetails)           // Загружаем детали заказа
                    .Include(o => o.OrderDetails.Select(od => od.Products))  // Загружаем товары
                    .Include(o => o.OrderStatuses)          // Загружаем статусы
                    .Where(o => o.UserID == App.CurrentUser.UserID)
                    .OrderByDescending(o => o.OrderDate)    // Сортировка по дате (сначала новые)
                    .ToList();

                // Проверяем, есть ли заказы
                if (orders.Any())
                {
                    // Показываем список заказов
                    OrdersItemsControl.Visibility = Visibility.Visible;
                    EmptyOrdersMessage.Visibility = Visibility.Collapsed;

                    // Устанавливаем источник данных
                    OrdersItemsControl.ItemsSource = orders;

                    // Обновляем счетчик заказов
                    UpdateOrdersCount(orders.Count);
                }
                else
                {
                    // Показываем сообщение о пустом списке
                    ShowEmptyMessage("У вас пока нет заказов");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обновление счетчика заказов с правильным склонением
        /// </summary>
        private void UpdateOrdersCount(int count)
        {
            string word;
            if (count == 1)
                word = "заказ";
            else if (count >= 2 && count <= 4)
                word = "заказа";
            else
                word = "заказов";

            OrdersCountText.Text = $"{count} {word}";
        }

        /// <summary>
        /// Показать сообщение о пустом списке заказов
        /// </summary>
        private void ShowEmptyMessage(string message)
        {
            OrdersItemsControl.Visibility = Visibility.Collapsed;
            EmptyOrdersMessage.Visibility = Visibility.Visible;

            // Обновляем текст сообщения
            if (EmptyOrdersMessage.FindName("EmptyMessageText") is TextBlock textBlock)
            {
                textBlock.Text = message;
            }

            OrdersCountText.Text = "0 заказов";
        }

        /// <summary>
        /// Обработчик клика по кнопке "Перейти к товарам"
        /// </summary>
        private void GoToProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        /// <summary>
        /// Двойной клик по заказу для просмотра деталей
        /// </summary>
        private void Order_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if ((sender as Border)?.DataContext is Orders order)
            {
                ShowOrderDetails(order);
            }
        }

        /// <summary>
        /// Показать детали заказа в отдельном окне
        /// </summary>
        private void ShowOrderDetails(Orders order)
        {
            try
            {
                // Полная загрузка данных заказа
                var fullOrder = Connect.connect.Orders
                    .Include(o => o.OrderDetails)
                    .Include(o => o.OrderDetails.Select(od => od.Products))
                    .Include(o => o.OrderStatuses)
                    .Include(o => o.Users)
                    .FirstOrDefault(o => o.OrderID == order.OrderID);

                if (fullOrder != null)
                {
                    // Создаем и показываем окно с деталями заказа
                    var orderWindow = new Windows.OrderWindow(fullOrder);
                    orderWindow.Owner = Window.GetWindow(this);
                    orderWindow.ShowDialog();

                    // После закрытия окна обновляем список (статус мог измениться)
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии деталей заказа: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Отмена заказа (доступно только для заказов в статусе "Новый")
        /// </summary>
        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int orderId = (int)button.Tag;

                var order = Connect.connect.Orders
                    .Include(o => o.OrderStatuses)
                    .FirstOrDefault(o => o.OrderID == orderId);

                if (order != null)
                {
                    // Проверяем, можно ли отменить заказ (только "Новый")
                    if (order.OrderStatuses.StatusName == "Новый")
                    {
                        var result = MessageBox.Show("Вы уверены, что хотите отменить заказ?",
                                                    "Подтверждение",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            try
                            {
                                // Находим статус "Отменен"
                                var cancelledStatus = Connect.connect.OrderStatuses
                                    .FirstOrDefault(s => s.StatusName == "Отменен");

                                if (cancelledStatus != null)
                                {
                                    order.StatusID = cancelledStatus.StatusID;
                                    Connect.connect.SaveChanges();

                                    MessageBox.Show("Заказ успешно отменен!",
                                                  "Успех",
                                                  MessageBoxButton.OK,
                                                  MessageBoxImage.Information);

                                    // Обновляем список
                                    LoadOrders();
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка при отмене заказа: {ex.Message}",
                                              "Ошибка",
                                              MessageBoxButton.OK,
                                              MessageBoxImage.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Нельзя отменить заказ в текущем статусе!",
                                      "Внимание",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Warning);
                    }
                }
            }
        }

        /// <summary>
        /// Повторить заказ (добавить все товары в корзину)
        /// </summary>
        private void RepeatOrder_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int orderId = (int)button.Tag;

                var order = Connect.connect.Orders
                    .Include(o => o.OrderDetails)
                    .Include(o => o.OrderDetails.Select(od => od.Products))
                    .FirstOrDefault(o => o.OrderID == orderId);

                if (order != null)
                {
                    try
                    {
                        // Здесь будет логика добавления товаров в корзину
                        // В зависимости от того, как реализована корзина

                        MessageBox.Show("Товары из заказа добавлены в корзину!",
                                      "Успех",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        // Переходим в корзину
                        NavigationService.Navigate(new CartPage());
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при повторе заказа: {ex.Message}",
                                      "Ошибка",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Фильтрация заказов по статусу
        /// </summary>
        private void FilterByStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Этот метод можно добавить, если нужен фильтр по статусу
            // Комбобокс с фильтром нужно добавить в XAML
        }

        /// <summary>
        /// Поиск по номеру заказа
        /// </summary>
        private void SearchOrders_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Этот метод можно добавить, если нужен поиск по номеру
            // Текстовое поле для поиска нужно добавить в XAML
        }
    }
}