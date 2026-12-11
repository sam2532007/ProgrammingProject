using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace OrderInfo
{
    public class Product
    {
        //read only prop
        public int ProductId { get; }
        public int StockQuantity { get; set; }
        public string ProductName { get; } = string.Empty;
        public decimal ProductPrice { get; }

        public Product(int id, string name, decimal price, int stock)
        {
            ProductId = id;
            ProductName = name;
            ProductPrice = price;
            StockQuantity = stock;
        }
        public override string ToString()
        {
            return $"product name {ProductName}, product price {ProductPrice}, product id {ProductId}," +
                $" product stock quantity{StockQuantity}";
        }
    }
}
