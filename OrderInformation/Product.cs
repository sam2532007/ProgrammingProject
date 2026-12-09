using System;
using System.Collections.Generic;
using System.Text;

namespace OrderInfo
{
    public class Product
    {
        public int ProductId { get; set; }
        public int StockQuantity { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
    }
}
