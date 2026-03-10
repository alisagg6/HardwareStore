using System;
using System.Linq;
using System.Windows;
using HardwareStore.db;

namespace HardwareStore.Windows
{
    public partial class ProductWindow : Window
    {
        private Products _product;
        private bool _isEditMode;

        public ProductWindow()
        {
            InitializeComponent();
            _isEditMode = false;
            LoadComboBoxes();
            TitleText.Text = "Добавление товара";
        }

        public ProductWindow(Products product) : this()
        {
            _product = product;
            _isEditMode = true;
            TitleText.Text = "Редактирование товара";
            LoadProductData();
        }

        /// <summary>
        /// Загрузка категорий и производителей в выпадающие списки
        /// </summary>
        private void LoadComboBoxes()
        {
            try
            {
                CategoryComboBox.ItemsSource = Connect.connect.Categories.ToList();
                ManufacturerComboBox.ItemsSource = Connect.connect.Manufacturers.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загрузка данных товара для редактирования
        /// </summary>
        private void LoadProductData()
        {
            if (_product != null)
            {
                ProductNameTextBox.Text = _product.ProductName;
                DescriptionTextBox.Text = _product.Description;
                PriceTextBox.Text = _product.Price.ToString("F2");
                StockQuantityTextBox.Text = _product.StockQuantity.ToString();
                CategoryComboBox.SelectedValue = _product.CategoryID;
                ManufacturerComboBox.SelectedValue = _product.ManufacturerID;
            }
        }

        /// <summary>
        /// Валидация введенных данных
        /// </summary>
        private bool ValidateInput()
        {
            // Проверка названия
            if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text))
            {
                MessageBox.Show("Введите название товара!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                ProductNameTextBox.Focus();
                return false;
            }

            // Проверка цены
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену (положительное число)!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PriceTextBox.Focus();
                return false;
            }

            // Проверка количества
            if (!int.TryParse(StockQuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (целое неотрицательное число)!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                StockQuantityTextBox.Focus();
                return false;
            }

            // Проверка выбора категории
            if (CategoryComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                CategoryComboBox.Focus();
                return false;
            }

            // Проверка выбора производителя
            if (ManufacturerComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                ManufacturerComboBox.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Сохранение товара
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                decimal price = decimal.Parse(PriceTextBox.Text);
                int quantity = int.Parse(StockQuantityTextBox.Text);
                int categoryId = (int)CategoryComboBox.SelectedValue;
                int manufacturerId = (int)ManufacturerComboBox.SelectedValue;

                if (_isEditMode)
                {
                    // Обновление существующего товара
                    _product.ProductName = ProductNameTextBox.Text.Trim();
                    _product.Description = DescriptionTextBox.Text?.Trim();
                    _product.Price = price;
                    _product.StockQuantity = quantity;
                    _product.CategoryID = categoryId;
                    _product.ManufacturerID = manufacturerId;

                    Connect.connect.SaveChanges();

                    MessageBox.Show("Товар успешно обновлен!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Создание нового товара
                    var newProduct = new Products
                    {
                        ProductName = ProductNameTextBox.Text.Trim(),
                        Description = DescriptionTextBox.Text?.Trim(),
                        Price = price,
                        StockQuantity = quantity,
                        CategoryID = categoryId,
                        ManufacturerID = manufacturerId
                    };

                    Connect.connect.Products.Add(newProduct);
                    Connect.connect.SaveChanges();

                    MessageBox.Show("Товар успешно добавлен!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Отмена и закрытие окна
        /// </summary>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Отменить изменения?", "Подтверждение",
                                       MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }

        /// <summary>
        /// Обработка нажатия клавиш
        /// </summary>
        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                SaveButton_Click(sender, e);
            }
            else if (e.Key == System.Windows.Input.Key.Escape)
            {
                CancelButton_Click(sender, e);
            }
        }
    }
}