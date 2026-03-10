using HardwareStore.db;
using HardwareStore.Windows;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HardwareStore.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CheckAdminAccess())
                {
                    return;
                }

                LoadProducts();
                LoadUsersSimple();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки страницы: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private bool CheckAdminAccess()
        {
            try
            {
                if (App.CurrentUser == null)
                {
                    MessageBox.Show("Необходимо авторизоваться!", "Доступ запрещен",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService?.GoBack();
                    return false;
                }

                if (App.CurrentUser.RoleID != 1)
                {
                    MessageBox.Show("У вас нет прав доступа к этой странице!", "Доступ запрещен",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService?.GoBack();
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void LoadUsersSimple()
        {
            try
            {
                var users = Connect.connect.Users.ToList();
                var userList = new System.Collections.Generic.List<UserDisplay>();

                foreach (var user in users)
                {
                    string roleName = "Неизвестно";

                    try
                    {
                        var role = Connect.connect.Roles.FirstOrDefault(r => r.RoleID == user.RoleID);
                        if (role != null)
                            roleName = role.RoleName;
                    }
                    catch
                    {
                        roleName = "Ошибка";
                    }

                    // ИСПРАВЛЕНИЕ: обрабатываем возможный null в RegistrationDate
                    DateTime registrationDate;
                    if (user.RegistrationDate.HasValue)
                    {
                        registrationDate = user.RegistrationDate.Value;
                    }
                    else
                    {
                        registrationDate = DateTime.Now; // или любая другая дата по умолчанию
                    }

                    userList.Add(new UserDisplay
                    {
                        UserID = user.UserID,
                        Email = user.Email ?? "",
                        FirstName = user.FirstName ?? "",
                        LastName = user.LastName ?? "",
                        Phone = user.Phone ?? "",
                        RoleName = roleName,
                        RegistrationDate = registrationDate, // Теперь это DateTime, а не DateTime?
                        IsActive = user.IsActive ?? false
                    });
                }

                UsersGrid.ItemsSource = userList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);

                UsersGrid.ItemsSource = GetTestUsers();
            }
        }

        public class UserDisplay
        {
            public int UserID { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public string RoleName { get; set; }
            public DateTime RegistrationDate { get; set; } // Это DateTime (не nullable)
            public bool IsActive { get; set; }
        }

        private System.Collections.Generic.List<UserDisplay> GetTestUsers()
        {
            return new System.Collections.Generic.List<UserDisplay>
            {
                new UserDisplay
                {
                    UserID = 1,
                    Email = "admin@test.com",
                    FirstName = "Админ",
                    LastName = "Админов",
                    Phone = "+7 (999) 123-45-67",
                    RoleName = "Администратор",
                    RegistrationDate = DateTime.Now,
                    IsActive = true
                },
                new UserDisplay
                {
                    UserID = 2,
                    Email = "user@test.com",
                    FirstName = "Иван",
                    LastName = "Иванов",
                    Phone = "+7 (999) 765-43-21",
                    RoleName = "Клиент",
                    RegistrationDate = DateTime.Now,
                    IsActive = true
                }
            };
        }

        private void LoadProducts()
        {
            try
            {
                var products = Connect.connect.Products
                    .Select(p => new
                    {
                        p.ProductID,
                        p.ProductName,
                        p.Description,
                        p.Price,
                        p.StockQuantity,
                        CategoryName = p.Categories != null ? p.Categories.CategoryName : "Без категории",
                        ManufacturerName = p.Manufacturers != null ? p.Manufacturers.ManufacturerName : "Без производителя"
                    })
                    .ToList();

                ProductsGrid.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrders()
        {
            try
            {
                var orders = Connect.connect.Orders
                    .Select(o => new
                    {
                        o.OrderID,
                        UserName = o.Users != null ? o.Users.FirstName + " " + o.Users.LastName : "Неизвестно",
                        OrderDate = o.OrderDate,
                        StatusName = o.OrderStatuses != null ? o.OrderStatuses.StatusName : "Неизвестно",
                        o.TotalAmount,
                        o.ShippingAddress
                    })
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                OrdersGrid.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new ProductWindow();
                window.Owner = Window.GetWindow(this);
                window.ShowDialog();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                if (button?.Tag != null)
                {
                    int productId = (int)button.Tag;
                    var product = Connect.connect.Products
                        .FirstOrDefault(p => p.ProductID == productId);

                    if (product != null)
                    {
                        var window = new ProductWindow(product);
                        window.Owner = Window.GetWindow(this);
                        window.ShowDialog();
                        LoadProducts();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                if (button?.Tag != null)
                {
                    int productId = (int)button.Tag;
                    var product = Connect.connect.Products
                        .FirstOrDefault(p => p.ProductID == productId);

                    if (product != null)
                    {
                        var result = MessageBox.Show($"Удалить товар '{product.ProductName}'?",
                                                    "Подтверждение",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            Connect.connect.Products.Remove(product);
                            Connect.connect.SaveChanges();
                            MessageBox.Show("Товар удален", "Успех",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadProducts();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (OrdersGrid.SelectedItem != null)
                {
                    dynamic selected = OrdersGrid.SelectedItem;
                    int orderId = selected.OrderID;

                    var order = Connect.connect.Orders
                        .FirstOrDefault(o => o.OrderID == orderId);

                    if (order != null)
                    {
                        var window = new OrderWindow(order);
                        window.Owner = Window.GetWindow(this);
                        window.ShowDialog();
                        LoadOrders();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}