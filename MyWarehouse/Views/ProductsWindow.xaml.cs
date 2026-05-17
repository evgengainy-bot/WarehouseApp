using System.Windows;
using MyWarehouse.Models;

namespace MyWarehouse.Views
{
    public partial class ProductsWindow : Window
    {
        public ProductsWindow(Warehouse warehouse)
        {
            InitializeComponent();
            tbTitle.Text = $"Товары на складе: {warehouse.WhName}";
            dgProducts.ItemsSource = warehouse.Products;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}