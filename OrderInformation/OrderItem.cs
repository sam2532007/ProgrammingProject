using System;
using System.Collections.Generic;
using System.Text;

namespace OrderInfo
{
    public class OrderItem
    {
        public int ProductId { get; set; }
        public decimal ItemUnitPrice { get; set; }
        public int ItemQuantity { get; set; }
        //other info could be added but for now this is enough ig
    }
}
