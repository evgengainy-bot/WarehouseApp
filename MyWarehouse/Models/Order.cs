using System;
using System.Collections.ObjectModel;

namespace MyWarehouse.Models
{
    public enum OrderType
    {
        Income,   // Приход
        Outcome   // Расход
    }

    public class Order
    {
        public static long OrdersCounter = 0;

        public long OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderType Type { get; set; }
        public long WarehouseId { get; set; }
        public string Comment { get; set; }
        public ObservableCollection<OrderItem> Items { get; set; }

        public decimal TotalSum
        {
            get
            {
                decimal sum = 0;
                foreach (var item in Items)
                    sum += item.PriceAtMoment * item.Quantity;
                return sum;
            }
        }

        public Order()
        {
            OrderDate = DateTime.Now;
            Comment = "";
            Items = new ObservableCollection<OrderItem>();
        }

        public Order(OrderType type, long warehouseId, string comment = "")
        {
            OrderId = ++OrdersCounter;
            OrderDate = DateTime.Now;
            Type = type;
            WarehouseId = warehouseId;
            Comment = comment;
            Items = new ObservableCollection<OrderItem>();
        }
    }
}