using OrderInfo;
using System.ComponentModel.Design;
using System.Data;
using System.Xml;

namespace OrderInfo
{
    public class OrderManager
    {

        private List<Order> orders;
        private List<Product> products;
        private int nextOrderId;
        private int nextCustomerId;

        public OrderManager()
        {
            orders = new List<Order>();
            products = new List<Product>();
            nextOrderId = 1;
            nextCustomerId = 1;
        }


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
        public void addOrder()
        {
            Console.WriteLine("enter the shipping address :");
            string? address = Console.ReadLine();
            if (!string.IsNullOrEmpty(address))
            {
                int orderid = nextOrderId++;
                Order order = new Order(orderid, nextCustomerId, address);
                orders.Add(order);
            }
            else
            {
                Console.WriteLine("shipping address is required ");
                return;
            }
        }

        public void editOrder(int orderid)
        {
            Order? found = GetOrderById(orderid);
            if (found != null)
            {
                if (found.Status == "Pending")
                {
                    Console.WriteLine("enter the new shipping address : ");
                    string? newAddress = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newAddress))
                    {
                        found.Shippingaddress = newAddress;
                        Console.WriteLine("address updated");
                    }
                    else
                    {
                        Console.WriteLine("invalid address");
                    }
                }
                else
                {
                    Console.WriteLine("order address can only be changed while pending");
                }

                //the admin has the authority to change the status or other properties
                //and the user can't change the status or the id, but can change the address of shipping??
            }
            else
            {
                Console.WriteLine("order not found");
                return;
            }

        }
        public void deleteoOrder(int orderid)
        {
            Order? found = GetOrderById(orderid);

            if (found != null)
            {
                if (found.OrderId == orderid)
                {
                    bool removed = orders.Remove(found);

                    if (removed == true)
                    {
                        Console.WriteLine("the order has been removed successfully");
                        foreach (OrderItem item in found.Items)
                        {
                            item.product.StockQuantity += item.ItemQuantity;
                        }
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
        public void DisplayOrderItems(Order order)
        {
            foreach (OrderItem item in order.Items)
            {
                decimal subtotal = item.ItemQuantity * item.ItemUnitPrice;

                Console.WriteLine($"Product ID: {item.product.ProductId}");
                Console.WriteLine($"Quantity: {item.ItemQuantity}");
                Console.WriteLine($"Unit Price: {item.ItemUnitPrice}");
                Console.WriteLine($"Subtotal: {subtotal}");
            }
        }

        public void DisplayOrderById(int orderid)
        {
            Order? found = GetOrderById(orderid);
            if (found != null)
            {
                Console.WriteLine(found.ToString());
                DisplayOrderItems(found);
            }
            else
            {
                Console.WriteLine("order not found");
            }
        }


        //item management
        public void AdditemtoOrder(int orderid, int productid)
        {
            Order? order = GetOrderById(orderid);
            Product? product = GetProductById(productid);

            if (product == null || order == null)
            {
                Console.WriteLine("invalid order or product");
                return;
            }
            if (order.Status != "Pending")
            {
                Console.WriteLine("can't modify the quantity");
                return;
            }
            Console.WriteLine("add item quantity :");
            int Quantity = Convert.ToInt32(Console.ReadLine());
            if (Quantity <= 0)
            {
                Console.WriteLine("invalid quantity");
                return;
            }

            else
            {
                if (product.StockQuantity < Quantity)
                {
                    Console.WriteLine("insufficient stock");
                }
                else
                {
                    OrderItem item = new OrderItem(Quantity, product);
                    order.Items.Add(item);
                    product.StockQuantity -= Quantity;
                }
            }
        }
        public void Editorderitem(int orderid, int productid)
        {
            Order? found = GetOrderById(orderid);
            OrderItem? founditem;
            if (found != null)
            {
                foreach (OrderItem item in found.Items)
                {
                    if (item.product.ProductId == productid)
                    {
                        founditem = item;
                        Console.WriteLine("enter the new quantity: ");
                        int newQuantity = Convert.ToInt32(Console.ReadLine());
                        int difference = newQuantity - founditem.ItemQuantity;
                        founditem.ItemQuantity = newQuantity;
                        founditem.product.StockQuantity -= difference;
                        break;
                    }
                }
            }
            else
            {
                Console.WriteLine("item not found");
            }
        }
        public void DeleteOrderitem(int orderid, int productid)
        {
            Order? found = GetOrderById(orderid);
            OrderItem? founditem = null;
            if (found != null)
            {
                foreach (OrderItem item in found.Items)
                {
                    if (item.product.ProductId == productid)
                    {
                        founditem = item;
                        founditem.product.StockQuantity += founditem.ItemQuantity;
                        break;
                    }

                }
                if (founditem == null)
                {
                    Console.WriteLine("no item found");
                    return;
                }
                found.Items.Remove(founditem);
                Console.WriteLine("item has been removed");
            }
            else
            {
                Console.WriteLine("no item found");
                return;
            }
        }

        public void DisplayOrderItems(int orderid) { }


        //product management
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
        public void addProduct(int productid)
        {
            Product? product = GetProductById(productid);
            if (product == null)
            {
                Console.WriteLine("product not found");
            }
            else
            {
                Product product1 = new Product(productid, product.ProductName, product.ProductPrice, product.StockQuantity);
                products.Add(product1);

            }
        }

        //public void EditProduct(int productid) { }//only admins can access will do later
        public void DeleteProduct(int productid)
        {
            Product? found = GetProductById(productid);

            if (found != null)
            {
                if (found.ProductId == productid)
                {
                    bool removed = products.Remove(found);

                    if (removed == true)
                    {
                        Console.WriteLine("the product has been removed successfully");

                    }
                    else
                    {
                        Console.WriteLine("something went wrong, product not deleted");
                    }
                }
            }
            else
            {
                Console.WriteLine("product not found");
            }

        }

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
        public int LastOrderId
        {
            get { return nextOrderId - 1; }
        }

        public void addProduct(int id, string name, decimal price, int stock)
        {
            if (GetProductById(id) != null)
            {
                Console.WriteLine("product already exists");
                return;
            }

            Product product = new Product(id, name, price, stock);
            products.Add(product);

            Console.WriteLine("product added successfully");
        }

        public void DisplayAllProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("no products available");
                return;
            }

            foreach (Product product in products)
            {
                Console.WriteLine(product.ToString());
            }
        }



    }
}