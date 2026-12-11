using System;
using System.Collections.Generic;
using System.Text;

namespace OrderInfo
{
    public class OrderItem
    {
        public Product product { get; set; }
        public decimal ItemUnitPrice { get; set; }
        public int ItemQuantity { get; set; }
        //other props could be added

        public OrderItem(decimal itemunitprice, int qty, Product product)
        {
            this.product = product;
            ItemUnitPrice = product.ProductPrice;
            ItemQuantity= qty;

        }
    }
}
