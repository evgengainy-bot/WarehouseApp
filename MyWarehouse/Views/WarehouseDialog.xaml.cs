using System.Windows;

namespace MyWarehouse.Views
{
    public partial class WarehouseDialog : Window
    {
        public string WhName { get; private set; } = "";
        public string WhAddress { get; private set; } = "";

        public WarehouseDialog(string name = "", string address = "")
        {
            InitializeComponent();
            tbName.Text = name;
            tbAddress.Text = address;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите название склада!", "Ошибка");
                return;
            }
            WhName = tbName.Text.Trim();
            WhAddress = tbAddress.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}