namespace OrderInfo
{
    public class OrderManager
    {
        public List<Order> orders = new List<Order>();
        public List<Product> products = new List<Product>();
        //could add a customer list

        public Order? GetOrderById(int orderid)
        {
            foreach (Order o in orders)
            {
                if (o.OrderId == orderid)
                {
                    return o;
                }
            }
            return null;
        }

        public void DisplayOrderById(int orderid)
        {
            Order? found = GetOrderById(orderid);
            if (found != null)
            {
                Console.WriteLine($"order id {found.OrderId}, order status{found.Status}, order time {found.CreatedAt}, " +
                    $" customer id {found.CustomerId}, order items {found.Items}");
                //displaying each item
                foreach (OrderItem item in found.Items)
                {
                    Console.WriteLine($"item quantity {item.ItemQuantity}, item unit price{item.ItemUnitPrice}, product id {item.ProductId}");
                }

            }
            else
            {
                Console.WriteLine("order not found");
            }
        }

    }
}
