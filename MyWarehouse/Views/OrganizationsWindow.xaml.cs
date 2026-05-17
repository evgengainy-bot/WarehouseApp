using System;
using System.Linq;
using System.Windows;
using MyWarehouse.Models;

namespace MyWarehouse.Views
{
    public partial class OrganizationsWindow : Window
    {
        private Organization? _selected;

        public OrganizationsWindow()
        {
            InitializeComponent();
            LoadOrgs();
        }

        private void LoadOrgs()
        {
            var orgs = App.AppContext.Organizations;
            lbxOrganizations.ItemsSource = orgs;
            if (orgs.Any()) lbxOrganizations.SelectedIndex = 0;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OrganizationDialog();
            if (dialog.ShowDialog() == true)
            {
                var newOrg = new Organization(dialog.OrgName);
                App.AppContext.Organizations.Add(newOrg);
                LoadOrgs();
                MessageBox.Show($"Организация '{dialog.OrgName}' добавлена!", "Успех");
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            _selected = lbxOrganizations.SelectedItem as Organization;
            if (_selected == null)
            {
                MessageBox.Show("Выберите организацию!");
                return;
            }
            var dialog = new OrganizationDialog(_selected.OrgName);
            if (dialog.ShowDialog() == true)
            {
                _selected.OrgName = dialog.OrgName;
                LoadOrgs();
                MessageBox.Show("Организация изменена!", "Успех");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            _selected = lbxOrganizations.SelectedItem as Organization;
            if (_selected == null)
            {
                MessageBox.Show("Выберите организацию!");
                return;
            }
            var confirm = new ConfirmDialog($"Удалить '{_selected.OrgName}'?", _selected.OrgName);
            if (confirm.ShowDialog() == true)
            {
                App.AppContext.Organizations.Remove(_selected);
                LoadOrgs();
                MessageBox.Show("Организация удалена!", "Успех");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}