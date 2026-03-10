using HardwareStore.db;
using HardwareStore.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HardwareStore.Pages
{
    public partial class ProductsPage : Page
    {
        // Статическая корзина для всего приложения
        private static List<CartItem> cartItems = new List<CartItem>();

        public ProductsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        // Загрузка категорий для фильтра (только те, у которых есть товары)
        private void LoadCategories()
        {
            try
            {
                var categories = Connect.connect.Categories
                    .Where(c => c.Products.Any()) // Только категории с товарами
                    .OrderBy(c => c.CategoryName)
                    .Select(c => new
                    {
                        c.CategoryID,
                        c.CategoryName
                        // Убрано ProductCount
                    })
                    .ToList();

                var categoryList = new List<dynamic>();
                categoryList.Add(new { CategoryID = 0, CategoryName = "Все категории" });

                foreach (var cat in categories)
                {
                    categoryList.Add(new
                    {
                        CategoryID = cat.CategoryID,
                        CategoryName = cat.CategoryName // Только название, без числа
                    });
                }

                CategoryComboBox.ItemsSource = categoryList;
                CategoryComboBox.DisplayMemberPath = "CategoryName";
                CategoryComboBox.SelectedValuePath = "CategoryID";
                CategoryComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Загрузка всех товаров
        private void LoadProducts()
        {
            try
            {
                var products = Connect.connect.Products
                    .Include(p => p.Categories)
                    .Include(p => p.Manufacturers)
                    .Select(p => new
                    {
                        p.ProductID,
                        p.ProductName,
                        p.Description,
                        p.Price,
                        p.StockQuantity,
                        CategoryName = p.Categories.CategoryName,
                        ManufacturerName = p.Manufacturers.ManufacturerName
                    })
                    .OrderBy(p => p.ProductName)
                    .ToList();

                ProductsGrid.ItemsSource = products;

                // Показываем/скрываем сообщение о пустом списке
                EmptyMessage.Visibility = products.Any() ? Visibility.Collapsed : Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Применение фильтров
        private void ApplyFilter()
        {
            try
            {
                string searchText = SearchTextBox.Text?.ToLower() ?? "";
                int categoryId = 0;

                if (CategoryComboBox.SelectedValue != null)
                {
                    int.TryParse(CategoryComboBox.SelectedValue.ToString(), out categoryId);
                }

                var query = Connect.connect.Products
                    .Include(p => p.Categories)
                    .Include(p => p.Manufacturers)
                    .AsQueryable();

                // Фильтр по категории
                if (categoryId > 0)
                {
                    query = query.Where(p => p.CategoryID == categoryId);
                }

                // Фильтр по поиску
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(p =>
                        p.ProductName.ToLower().Contains(searchText) ||
                        (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
                        p.Manufacturers.ManufacturerName.ToLower().Contains(searchText));
                }

                var filteredProducts = query
                    .Select(p => new
                    {
                        p.ProductID,
                        p.ProductName,
                        p.Description,
                        p.Price,
                        p.StockQuantity,
                        CategoryName = p.Categories.CategoryName,
                        ManufacturerName = p.Manufacturers.ManufacturerName
                    })
                    .OrderBy(p => p.ProductName)
                    .ToList();

                ProductsGrid.ItemsSource = filteredProducts;
                EmptyMessage.Visibility = filteredProducts.Any() ? Visibility.Collapsed : Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчики фильтров
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilter();

        // Сброс фильтров
        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            CategoryComboBox.SelectedIndex = 0;
        }

        // Добавление в корзину (только 1 товар)
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                var result = MessageBox.Show("Для добавления товаров в корзину необходимо войти в систему.\nХотите перейти на страницу входа?",
                                            "Внимание",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    NavigationService.Navigate(new LoginPage());
                }
                return;
            }

            var button = sender as Button;
            if (button?.Tag != null)
            {
                int productId = (int)button.Tag;

                try
                {
                    var product = Connect.connect.Products
                        .FirstOrDefault(p => p.ProductID == productId);

                    if (product != null)
                    {
                        // Проверяем наличие на складе
                        if (product.StockQuantity <= 0)
                        {
                            MessageBox.Show("Товара нет в наличии!", "Внимание",
                                          MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        // Добавляем только 1 товар
                        AddToCart(product, 1);

                        MessageBox.Show($"Товар '{product.ProductName}' добавлен в корзину!",
                                      "Успешно",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении в корзину: {ex.Message}",
                                  "Ошибка",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                }
            }
        }

        // Статический метод для добавления в корзину
        public static void AddToCart(Products product, int quantity = 1)
        {
            if (product == null) return;

            var existingItem = cartItems.FirstOrDefault(i => i.ProductID == product.ProductID);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    Price = product.Price,
                    Quantity = quantity
                });
            }
        }

        // Статический метод для получения корзины
        public static List<CartItem> GetCartItems()
        {
            return cartItems;
        }

        // Статический метод для очистки корзины
        public static void ClearCart()
        {
            cartItems.Clear();
        }

        // Статический метод для удаления товара из корзины
        public static void RemoveFromCart(int productId)
        {
            var item = cartItems.FirstOrDefault(i => i.ProductID == productId);
            if (item != null)
            {
                cartItems.Remove(item);
            }
        }

        // Статический метод для обновления количества
        public static void UpdateQuantity(int productId, int quantity)
        {
            var item = cartItems.FirstOrDefault(i => i.ProductID == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cartItems.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }
        }
    }
}