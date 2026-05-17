using System.Windows;

namespace MyWarehouse.Views
{
    public partial class OrganizationDialog : Window
    {
        public string OrgName { get; private set; } = "";

        public OrganizationDialog(string existingName = "")
        {
            InitializeComponent();
            tbName.Text = existingName;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите название!", "Ошибка");
                return;
            }
            OrgName = tbName.Text.Trim();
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