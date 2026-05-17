using System.Collections.ObjectModel;
using MyWarehouse.Models;

namespace MyWarehouse
{
    public class AppContext
    {
        public ObservableCollection<Organization> Organizations { get; set; }

        public AppContext()
        {
            Organizations = new ObservableCollection<Organization>();
            FillTestData();
        }

        private void FillTestData()
        {
            Organization.OrgCounter = 0;
            Warehouse.WarehousesCounter = 0;

            var org1 = new Organization("Рога и копыта, ООО");
            var org2 = new Organization("Пупкин и сыновья, ООО");

            var wh1 = new Warehouse("Склад №1", "Москва, ул. Ленина 1", org1.OrgId);
            var wh2 = new Warehouse("Склад №2", "Москва, ул. Садовая 5", org1.OrgId);
            org1.Warehouses.Add(wh1);
            org1.Warehouses.Add(wh2);

            var wh3 = new Warehouse("Склад Пупкина", "СПб, Невский 10", org2.OrgId);
            org2.Warehouses.Add(wh3);

            Organizations.Add(org1);
            Organizations.Add(org2);
        }
    }
}