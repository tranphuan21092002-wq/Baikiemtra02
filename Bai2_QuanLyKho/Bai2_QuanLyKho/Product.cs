using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Bai2_QuanLyKho
{
    public class Product
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // Luu duong dan anh san pham
        public string ImagePath { get; set; }

        public Product()
        {
        }

        public Product(string id, string name,
            string category, decimal price,
            int quantity, string imagePath)
        {
            ProductId = id;
            ProductName = name;
            Category = category;
            Price = price;
            Quantity = quantity;
            ImagePath = imagePath;
        }
    }
}

