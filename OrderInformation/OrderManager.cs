namespace OrderInfo
{
    public class OrderManager
    {

        private List<Order> orders = new List<Order>();
        private List<Product> products = new List<Product>();
        //order management using crud that i just heard about not long ago
        public void addOrder() { }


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

        public void editOrder(int orderid) 
        {
            Order? found = GetOrderById(orderid);
            if(found != null)
            {
                
            }
        }
        public void deleteoOrder(int orderid) 
        {
            Order? found = GetOrderById(orderid);
            if(found != null)
            {
                if (found.OrderId == orderid)
                {
                    bool removed = orders.Remove(found);

                    if(removed==true)
                    {
                        Console.WriteLine("the order has been removed successfuly ");
                    }
                    else
                    {
                        Console.WriteLine("something went wrong, order not deleted");
                    }
                }
            }
            else
            {
                Console.WriteLine("order not found");
            }
        }



        public void DisplayOrderById(int orderid)
        {
            Order? found = GetOrderById(orderid);
            if (found != null)
            {

                Console.WriteLine(found.ToString());
                //displaying each item
                foreach (OrderItem item in found.Items)
                {
                    decimal subtotal = item.ItemQuantity * item.ItemUnitPrice;
                    Console.WriteLine($"item quantity {item.ItemQuantity}, " +
                        $"item unit price{item.ItemUnitPrice}, product id {item.product.ProductId}" +
                        $"item subtotal {subtotal} ");
                }
            }
            else
            {
                Console.WriteLine("order not found");
            }
        }


        //item management
        public void AdditemtoOrder(int orderid, int productid) { }
        public void Editorderitem(int orderid, int productid) { }
        public void DeleteOrderitem(int orderid, int productid) { }
        public void DisplayOrderItems(int orderid) { }


        //product management
        public void addProduct() { }
        public Product? GetProductById(int productid)
        {
            foreach (Product p in products)
            {
                if (p.ProductId == productid)
                {
                    return p;
                }
            }
            return null;
        }
        public void EditProduct(int productid) { }
        public void DeleteProduct(int productid) { }

        public void DisplayProductById(int productid)
        {
            Product? found = GetProductById(productid);
            if (found != null)
            {
                Console.WriteLine(found.ToString());
            }
            else
            {
                Console.WriteLine("product not found");
            }
        }



    }
}
