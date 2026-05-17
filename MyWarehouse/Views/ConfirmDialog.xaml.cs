using System.Windows;

namespace MyWarehouse.Views
{
    public partial class ConfirmDialog : Window
    {
        private readonly string _expected;

        public ConfirmDialog(string message, string expectedName)
        {
            InitializeComponent();
            tbMessage.Text = message;
            _expected = expectedName;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (tbConfirm.Text.Trim() == _expected)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Название не совпадает!", "Ошибка");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}