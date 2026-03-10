using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HardwareStore.db;
using HardwareStore.Models;

namespace HardwareStore.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCart();
        }

        private void LoadCart()
        {
            try
            {
                if (App.CurrentUser == null)
                {
                    ShowEmptyCart("Для просмотра корзины необходимо войти в систему");
                    return;
                }

                var cartItems = ProductsPage.GetCartItems();

                if (cartItems.Any())
                {
                    ShowCartItems(cartItems);
                }
                else
                {
                    ShowEmptyCart("Ваша корзина пуста");
                }

                UpdateTotalInfo(cartItems);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки корзины: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void ShowCartItems(List<CartItem> cartItems)
        {
            CartItemsControl.Visibility = Visibility.Visible;
            EmptyCartMessage.Visibility = Visibility.Collapsed;
            CartItemsControl.ItemsSource = null;
            CartItemsControl.ItemsSource = cartItems;
        }

        private void ShowEmptyCart(string message)
        {
            CartItemsControl.Visibility = Visibility.Collapsed;
            EmptyCartMessage.Visibility = Visibility.Visible;
        }

        private void UpdateTotalInfo(List<CartItem> cartItems)
        {
            int totalItems = cartItems.Sum(item => item.Quantity);
            decimal totalPrice = cartItems.Sum(item => item.Total);

            string word = GetItemsWord(totalItems);

            ItemsCountText.Text = $"{totalItems} {word}";
            TotalItemsText.Text = totalItems.ToString();
            TotalPriceText.Text = totalPrice.ToString("C");
            CheckoutTotalText.Text = totalPrice.ToString("C"); // Для диалога
        }

        private string GetItemsWord(int count)
        {
            if (count == 1)
                return "товар";
            else if (count >= 2 && count <= 4)
                return "товара";
            else
                return "товаров";
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int productId = (int)button.Tag;
                var cartItems = ProductsPage.GetCartItems();
                var item = cartItems.FirstOrDefault(i => i.ProductID == productId);

                if (item != null)
                {
                    try
                    {
                        var product = Connect.connect.Products
                            .FirstOrDefault(p => p.ProductID == productId);

                        if (product != null && item.Quantity < product.StockQuantity)
                        {
                            ProductsPage.UpdateQuantity(productId, item.Quantity + 1);
                            RefreshCart();
                        }
                        else
                        {
                            MessageBox.Show($"Доступно только {product?.StockQuantity} шт.",
                                          "Внимание",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Warning);
                        }
                    }
                    catch
                    {
                        ProductsPage.UpdateQuantity(productId, item.Quantity + 1);
                        RefreshCart();
                    }
                }
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int productId = (int)button.Tag;
                var cartItems = ProductsPage.GetCartItems();
                var item = cartItems.FirstOrDefault(i => i.ProductID == productId);

                if (item != null)
                {
                    if (item.Quantity > 1)
                    {
                        ProductsPage.UpdateQuantity(productId, item.Quantity - 1);
                    }
                    else
                    {
                        var result = MessageBox.Show($"Удалить товар '{item.ProductName}' из корзины?",
                                                    "Подтверждение",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            ProductsPage.RemoveFromCart(productId);
                        }
                        else
                        {
                            return;
                        }
                    }

                    RefreshCart();
                }
            }
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                int productId = (int)button.Tag;
                var cartItems = ProductsPage.GetCartItems();
                var item = cartItems.FirstOrDefault(i => i.ProductID == productId);

                if (item != null)
                {
                    var result = MessageBox.Show($"Удалить товар '{item.ProductName}' из корзины?",
                                                "Подтверждение",
                                                MessageBoxButton.YesNo,
                                                MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        ProductsPage.RemoveFromCart(productId);
                        RefreshCart();
                    }
                }
            }
        }

        private void RefreshCart()
        {
            var cartItems = ProductsPage.GetCartItems();

            if (cartItems.Any())
            {
                ShowCartItems(cartItems);
            }
            else
            {
                ShowEmptyCart("Ваша корзина пуста");
            }

            UpdateTotalInfo(cartItems);
        }

        private void ContinueShopping_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void GoToProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        // Открытие диалога оформления заказа
        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            var cartItems = ProductsPage.GetCartItems();

            if (!cartItems.Any())
            {
                MessageBox.Show("Корзина пуста!", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (App.CurrentUser == null)
            {
                var result = MessageBox.Show("Для оформления заказа необходимо войти в систему.\nХотите перейти на страницу входа?",
                                            "Внимание",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    NavigationService.Navigate(new LoginPage());
                }
                return;
            }

            // Показываем диалог
            ShowCheckoutDialog();
        }

        // Показать диалог оформления заказа
        private void ShowCheckoutDialog()
        {
            Overlay.Visibility = Visibility.Visible;
            CheckoutDialog.Visibility = Visibility.Visible;

            // Предлагаем адрес из предыдущих заказов
            SuggestAddressFromPreviousOrders();
        }

        // Скрыть диалог оформления заказа
        private void HideCheckoutDialog()
        {
            Overlay.Visibility = Visibility.Collapsed;
            CheckoutDialog.Visibility = Visibility.Collapsed;
        }

        // Предложить адрес из предыдущих заказов
        private void SuggestAddressFromPreviousOrders()
        {
            try
            {
                if (App.CurrentUser != null)
                {
                    var lastOrder = Connect.connect.Orders
                        .Where(o => o.UserID == App.CurrentUser.UserID)
                        .OrderByDescending(o => o.OrderDate)
                        .FirstOrDefault();

                    if (lastOrder != null && !string.IsNullOrEmpty(lastOrder.ShippingAddress))
                    {
                        AddressTextBox.Text = lastOrder.ShippingAddress;
                    }
                }
            }
            catch
            {
                // Игнорируем ошибки при подсказке адреса
            }
        }

        // Подтверждение заказа
        private void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем адрес
            if (string.IsNullOrWhiteSpace(AddressTextBox.Text))
            {
                MessageBox.Show("Введите адрес доставки!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                AddressTextBox.Focus();
                return;
            }

            if (AddressTextBox.Text.Length < 10)
            {
                MessageBox.Show("Введите полный адрес (город, улица, дом, квартира)!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                AddressTextBox.Focus();
                return;
            }

            try
            {
                var cartItems = ProductsPage.GetCartItems();

                // Создание заказа
                var order = new Orders
                {
                    UserID = App.CurrentUser.UserID,
                    OrderDate = DateTime.Now,
                    StatusID = 1, // Новый заказ
                    ShippingAddress = AddressTextBox.Text.Trim(),
                    TotalAmount = cartItems.Sum(item => item.Total)
                };

                Connect.connect.Orders.Add(order);
                Connect.connect.SaveChanges();

                // Добавляем детали заказа
                foreach (var item in cartItems)
                {
                    var orderDetail = new OrderDetails
                    {
                        OrderID = order.OrderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        PriceAtPurchase = item.Price
                    };

                    Connect.connect.OrderDetails.Add(orderDetail);

                    // Обновляем количество товара на складе
                    var product = Connect.connect.Products
                        .FirstOrDefault(p => p.ProductID == item.ProductID);

                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                    }
                }

                Connect.connect.SaveChanges();

                // Если есть комментарий, сохраняем его (можно добавить поле в БД)
                if (!string.IsNullOrWhiteSpace(CommentTextBox.Text))
                {
                    // Здесь можно сохранить комментарий, если есть соответствующее поле
                    // Например, добавить поле Notes в таблицу Orders
                }

                // Очищаем корзину
                ProductsPage.ClearCart();

                // Скрываем диалог
                HideCheckoutDialog();

                MessageBox.Show($"Заказ №{order.OrderID} успешно оформлен!\n\n" +
                              $"Сумма заказа: {order.TotalAmount:C}\n" +
                              $"Статус: Новый\n" +
                              $"Адрес доставки: {order.ShippingAddress}",
                              "Заказ оформлен!",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                // Переходим на страницу заказов
                NavigationService.Navigate(new OrdersPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}\n\n" +
                              $"Проверьте подключение к базе данных.",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        // Отмена оформления заказа
        private void CancelCheckout_Click(object sender, RoutedEventArgs e)
        {
            HideCheckoutDialog();
            CommentTextBox.Text = ""; // Очищаем комментарий
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            var cartItems = ProductsPage.GetCartItems();

            if (!cartItems.Any())
            {
                MessageBox.Show("Корзина уже пуста!", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите очистить корзину?",
                                        "Подтверждение",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                ProductsPage.ClearCart();
                RefreshCart();
            }
        }
    }
}