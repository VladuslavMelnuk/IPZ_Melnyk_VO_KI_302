using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Collections.ObjectModel; 
using System.Collections.Specialized; 

namespace CarSeatShop.WpfApp
{
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();

            
            CartListView.ItemsSource = ShoppingCart.Items;

         
            UpdateTotalSum();

            ShoppingCart.Items.CollectionChanged += Items_CollectionChanged;
        }

        private void UpdateTotalSum()
        {
            double total = ShoppingCart.Items.Sum(item => item.Price);

            TotalSumText.Text = $"Загалом: {total:F2} грн"; 
        }

        private void Items_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            UpdateTotalSum();
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            Product selectedProduct = CartListView.SelectedItem as Product;

            if (selectedProduct != null)
            {
                ShoppingCart.RemoveItem(selectedProduct);
            }
            else
            {
                MessageBox.Show("Будь ласка, оберіть товар для видалення.");
            }
        }

        private void PlaceOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ShoppingCart.Items.Count == 0)
                {
                    MessageBox.Show("Ваш кошик порожній!");
                    return;
                }

                var productIds = ShoppingCart.Items.Select(item => item.Id.ToString());
                string idsString = string.Join(",", productIds);

                int temporaryUserId = 1; 
                string request = $"PLACE_ORDER|{temporaryUserId}|{idsString}";

                string response = NetworkClient.SendRequestToServer(request);

                if (response == "ORDER_SUCCESS")
                {
                    MessageBox.Show("Ваше замовлення успішно оформлено!");
                    ShoppingCart.Items.Clear();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Помилка при оформленні замовлення: " + response);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення до сервера: " + ex.Message);
            }
        }
    }
}