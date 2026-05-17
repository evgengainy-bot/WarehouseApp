using System;
using System.Linq;
using System.Windows;
using MyWarehouse.Models;

namespace MyWarehouse.Views
{
    public partial class WarehousesWindow : Window
    {
        private Organization _selectedOrg;
        private Warehouse _selectedWh;
        public event Action<Warehouse> WarehouseSelected;

        public WarehousesWindow()
        {
            InitializeComponent();
            LoadOrganizations();
        }

        private void LoadOrganizations()
        {
            cbOrganizations.ItemsSource = App.AppContext.Organizations;
            if (App.AppContext.Organizations.Any()) cbOrganizations.SelectedIndex = 0;
        }

        private void LoadWarehouses()
        {
            if (_selectedOrg != null)
            {
                lbxWarehouses.ItemsSource = _selectedOrg.Warehouses;
            }
        }

        private void CbOrganizations_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _selectedOrg = cbOrganizations.SelectedItem as Organization;
            LoadWarehouses();
        }

        private void LbxWarehouses_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _selectedWh = lbxWarehouses.SelectedItem as Warehouse;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWh == null)
            {
                MessageBox.Show("Выберите склад!");
                return;
            }
            WarehouseSelected?.Invoke(_selectedWh);
            this.Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}