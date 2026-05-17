using System.Windows;
using MyWarehouse.Views;
using MyWarehouse.Models;

namespace MyWarehouse
{
    public partial class MainWindow : Window
    {
        private Warehouse _selectedWarehouse;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenOrganizations_Click(object sender, RoutedEventArgs e)
        {
            new OrganizationsWindow().ShowDialog();
        }

        private void OpenWarehouses_Click(object sender, RoutedEventArgs e)
        {
            var window = new WarehousesWindow();
            window.WarehouseSelected += (wh) => { _selectedWarehouse = wh; };
            window.ShowDialog();
        }

        private void OpenProducts_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад!");
                return;
            }
            var window = new ProductsWindow(_selectedWarehouse);
            window.ShowDialog();
        }

        private void OpenOrders_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Модуль накладных будет добавлен позже");
        }
    }
}