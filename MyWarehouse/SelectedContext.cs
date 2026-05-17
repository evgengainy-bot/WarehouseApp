using MyWarehouse.Models;

namespace MyWarehouse
{
    public static class SelectedContext
    {
        public static Warehouse? CurrentWarehouse { get; set; }
        public static Organization? CurrentOrganization { get; set; }
    }
}