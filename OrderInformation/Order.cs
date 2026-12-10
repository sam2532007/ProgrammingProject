using System.Numerics;
using System.Threading.Channels;

namespace OrderInfo
{
    public class Order
    {
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending";//voltex' status whether shipped or not
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        //public decimal TotalPrice()
        //{
        //    decimal total = 0;
        //    foreach (OrderItem item in Items)
        //    {
        //        total += item.ItemUnitPrice * item.ItemQuantity;
        //    }
        //    return total;
        //}
        public decimal total()
        {
            decimal total = 0;
            for(int i =0; i <Items.Count; i++)
            {
                total += Items[i].ItemQuantity * Items[i].ItemQuantity;
            }
            return total;
        }
        
    }
}
