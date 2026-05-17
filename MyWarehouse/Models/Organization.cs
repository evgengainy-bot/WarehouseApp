using System.Collections.ObjectModel;

namespace MyWarehouse.Models
{
    public class Organization
    {
        public static long OrgCounter = 0;
        public long OrgId { get; set; }
        public string OrgName { get; set; }
        public ObservableCollection<Warehouse> Warehouses { get; set; }

        public Organization()
        {
            OrgName = "";
            Warehouses = new ObservableCollection<Warehouse>();
        }

        public Organization(string name)
        {
            OrgId = ++OrgCounter;
            OrgName = name;
            Warehouses = new ObservableCollection<Warehouse>();
        }
    }
}