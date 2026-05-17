using System.Collections.ObjectModel;

namespace MyWarehouse.Models
{
    public class Warehouse
    {
        public static long WarehousesCounter = 0;
        public long WhId { get; set; }
        public string WhName { get; set; }
        public string WhAddress { get; set; }
        public long OrgId { get; set; }
        public ObservableCollection<Product> Products { get; set; }

        public Warehouse()
        {
            WhName = "";
            WhAddress = "";
            Products = new ObservableCollection<Product>();
        }

        public Warehouse(string name, string address, long orgId)
        {
            WhId = ++WarehousesCounter;
            WhName = name;
            WhAddress = address;
            OrgId = orgId;
            Products = new ObservableCollection<Product>();
        }
    }
}