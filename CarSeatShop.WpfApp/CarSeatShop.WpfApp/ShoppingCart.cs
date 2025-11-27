using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CarSeatShop.WpfApp
{
    public static class ShoppingCart
    {

        public static ObservableCollection<Product> Items { get; private set; }

        static ShoppingCart()
        {
            Items = new ObservableCollection<Product>();
        }

        public static void AddItem(Product product)
        {
            Items.Add(product);
        }

        public static void RemoveItem(Product product)
        {
            Items.Remove(product);
        }
    }
}