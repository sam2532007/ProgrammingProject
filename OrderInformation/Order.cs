using System.Numerics;
using System.Threading.Channels;

namespace OrderInfo
{
    public class Order
    {
        //public Customer customer {get; set;} not my job 
        public int CustomerId { get; set; }
        public int OrderId { get;}
        public string Shippingaddress { get; set; }
        public DateTime CreatedAt { get; } = DateTime.Now;

        public string Status { get; private set; } = "Pending";
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal total()
        {
            decimal total = 0;
            for(int i =0; i <Items.Count; i++)
            {
                total += Items[i].ItemQuantity * Items[i].ItemUnitPrice;
            }
            return total;
        }
        public Order(int orderid, int customerid, string shippingaddress)
        {
            OrderId = orderid;
            CustomerId = customerid;
            Shippingaddress = shippingaddress;
        }
        public override string ToString()
        {
            return $"order id {OrderId}, order status{Status}, order time {CreatedAt}, " +
                    $" customer id {CustomerId}, order items {Items.Count}, order total {total()}";
        }
    }
}
