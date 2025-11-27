using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;

namespace CarSeatShop.WpfApp
{
    public partial class CatalogWindow : Window
    {
        public ObservableCollection<Product> Products { get; set; }

        public CatalogWindow()
        {
            InitializeComponent();
            Products = new ObservableCollection<Product>();
            ProductsListView.ItemsSource = Products;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                string response = NetworkClient.SendRequestToServer("GET_PRODUCTS");

                if (response.StartsWith("ERROR") || string.IsNullOrEmpty(response))
                {
                    MessageBox.Show("Не вдалося завантажити товари.");
                    return;
                }

                string[] productStrings = response.Split('|');

                foreach (string productStr in productStrings)
                {
                    string[] parts = productStr.Split('^');
                    if (parts.Length == 5)
                    {
                        Product newProduct = new Product
                        {
                            Id = int.Parse(parts[0]),
                            Name = parts[1],
                            Brand = parts[2],

                            Price = double.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture),

                            Description = parts[4]
                        };
                        Products.Add(newProduct);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні товарів: " + ex.Message);
            }
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            Product selectedProduct = ProductsListView.SelectedItem as Product;

            if (selectedProduct != null)
            {
                ShoppingCart.AddItem(selectedProduct);
                MessageBox.Show($"Товар '{selectedProduct.Name}' додано до кошика!");
            }
            else
            {
                MessageBox.Show("Будь ласка, оберіть товар зі списку.");
            }
        }

        private void GoToCartButton_Click(object sender, RoutedEventArgs e)
        {
            CartWindow cartWindow = new CartWindow();
            cartWindow.Show();
        }
    }
}